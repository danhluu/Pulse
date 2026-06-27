using System.Net.Http.Headers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pulse.Core.Enums;
using System.Threading.Channels;

namespace Pulse.Infrastructure.Connectors;

public class SlackConnector : BackgroundService, IConnectorService
{
    private static readonly TimeSpan StaleMessageWindow = TimeSpan.FromHours(24);
    private readonly Channel<RawMessage> messageChannel;
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IConfiguration configuration;
    private readonly ILogger<SlackConnector> logger;
    private readonly Dictionary<string, string> channelNameCache = new();
    private readonly Dictionary<string, string> userNameCache = new();

    public SlackConnector(
        Channel<RawMessage> messageChannel,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<SlackConnector> logger)
    {
        this.messageChannel = messageChannel;
        this.httpClientFactory = httpClientFactory;
        this.configuration = configuration;
        this.logger = logger;
    }

    public bool IsConnected { get; private set; }
    public string ConnectorName => "slack";
    public string? Workspace { get; private set; }
    public int ChannelCount => channelNameCache.Count;

    public Task StartAsync()
    {
        return Task.CompletedTask;
    }

    public async Task<ConnectorTestResult> TestAsync(CancellationToken cancellationToken = default)
    {
        var botToken = configuration["Slack:BotToken"];
        if (string.IsNullOrWhiteSpace(botToken))
        {
            return new ConnectorTestResult(false, "Slack bot token is not configured.");
        }

        var auth = await PostSlackApiAsync("https://slack.com/api/auth.test", botToken, null, cancellationToken);
        if (!auth.RootElement.GetProperty("ok").GetBoolean())
        {
            return new ConnectorTestResult(false, GetSlackError(auth));
        }

        Workspace = auth.RootElement.TryGetProperty("team", out var team)
            ? team.GetString()
            : Workspace;

        var testChannel = configuration["Slack:TestChannel"];
        if (string.IsNullOrWhiteSpace(testChannel))
        {
            return new ConnectorTestResult(true, "Slack auth succeeded. No Slack:TestChannel configured, so no message was sent.");
        }

        var payload = new Dictionary<string, string>
        {
            ["channel"] = testChannel,
            ["text"] = "Pulse Slack connector test succeeded."
        };

        var response = await PostSlackApiAsync("https://slack.com/api/chat.postMessage", botToken, payload, cancellationToken);
        return response.RootElement.GetProperty("ok").GetBoolean()
            ? new ConnectorTestResult(true, "Slack test message sent.")
            : new ConnectorTestResult(false, GetSlackError(response));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var backoff = TimeSpan.FromSeconds(1);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var socketUrl = await OpenSocketConnectionAsync(stoppingToken);
                if (socketUrl is null)
                {
                    IsConnected = false;
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                    continue;
                }

                using var webSocket = new ClientWebSocket();
                await webSocket.ConnectAsync(new Uri(socketUrl), stoppingToken);
                IsConnected = true;
                backoff = TimeSpan.FromSeconds(1);
                await ReceiveLoopAsync(webSocket, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                logger.LogError(ex, "Slack socket connection failed.");
            }

            await Task.Delay(backoff, stoppingToken);
            backoff = TimeSpan.FromSeconds(Math.Min(backoff.TotalSeconds * 2, 30));
        }
    }

    private async Task<string?> OpenSocketConnectionAsync(CancellationToken cancellationToken)
    {
        var appToken = configuration["Slack:AppToken"];
        if (string.IsNullOrWhiteSpace(appToken) || !appToken.StartsWith("xapp-", StringComparison.Ordinal))
        {
            logger.LogInformation("Slack connector is not configured with an xapp app token.");
            return null;
        }

        var response = await PostSlackApiAsync("https://slack.com/api/apps.connections.open", appToken, null, cancellationToken);
        if (!response.RootElement.GetProperty("ok").GetBoolean())
        {
            logger.LogWarning("Slack Socket Mode connection failed: {Error}", GetSlackError(response));
            return null;
        }

        return response.RootElement.GetProperty("url").GetString();
    }

    private async Task ReceiveLoopAsync(ClientWebSocket webSocket, CancellationToken cancellationToken)
    {
        var buffer = new byte[32 * 1024];

        while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            using var stream = new MemoryStream();
            WebSocketReceiveResult result;
            do
            {
                result = await webSocket.ReceiveAsync(buffer, cancellationToken);
                stream.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
                break;
            }

            var json = Encoding.UTF8.GetString(stream.ToArray());
            await HandleEnvelopeAsync(webSocket, json, cancellationToken);
        }
    }

    private async Task HandleEnvelopeAsync(
        ClientWebSocket webSocket,
        string json,
        CancellationToken cancellationToken)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var type = root.TryGetProperty("type", out var typeElement) ? typeElement.GetString() : string.Empty;

        if (type == "events_api" && root.TryGetProperty("payload", out var payload))
        {
            if (root.TryGetProperty("envelope_id", out var envelopeId))
            {
                await AcknowledgeAsync(webSocket, envelopeId.GetString(), cancellationToken);
            }

            if (payload.TryGetProperty("event", out var slackEvent))
            {
                await HandleMessageEventAsync(slackEvent, cancellationToken);
            }
        }
    }

    private async Task HandleMessageEventAsync(JsonElement slackEvent, CancellationToken cancellationToken)
    {
        if (!slackEvent.TryGetProperty("type", out var typeElement)
            || typeElement.GetString() != "message"
            || slackEvent.TryGetProperty("bot_id", out _))
        {
            return;
        }

        if (slackEvent.TryGetProperty("subtype", out var subtype)
            && string.Equals(subtype.GetString(), "bot_message", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var ts = GetString(slackEvent, "ts");
        var channelId = GetString(slackEvent, "channel");
        if (string.IsNullOrWhiteSpace(ts) || string.IsNullOrWhiteSpace(channelId))
        {
            return;
        }

        var receivedAt = SlackTimestampToUtc(ts);
        if (DateTime.UtcNow - receivedAt > StaleMessageWindow)
        {
            return;
        }

        var channelName = await GetChannelNameAsync(channelId, cancellationToken);
        var userId = GetString(slackEvent, "user");
        var senderName = string.IsNullOrWhiteSpace(userId)
            ? "Slack User"
            : await GetUserNameAsync(userId, cancellationToken);
        var threadTs = GetString(slackEvent, "thread_ts");
        var text = Truncate(GetString(slackEvent, "text"), 3000);
        var channelOrThread = string.IsNullOrWhiteSpace(threadTs)
            ? channelName
            : $"{channelName}/{threadTs}";

        await messageChannel.Writer.WriteAsync(
            new RawMessage(
                MessageSource.Slack,
                $"{channelId}:{ts}",
                $"Slack message in {channelName}",
                text,
                userId,
                senderName,
                channelOrThread,
                receivedAt),
            cancellationToken);
    }

    private async Task AcknowledgeAsync(
        ClientWebSocket webSocket,
        string? envelopeId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(envelopeId))
        {
            return;
        }

        var payload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { envelope_id = envelopeId }));
        await webSocket.SendAsync(payload, WebSocketMessageType.Text, true, cancellationToken);
    }

    private async Task<string> GetChannelNameAsync(string channelId, CancellationToken cancellationToken)
    {
        if (channelNameCache.TryGetValue(channelId, out var name))
        {
            return name;
        }

        var response = await PostSlackApiAsync(
            "https://slack.com/api/conversations.info",
            configuration["Slack:BotToken"],
            new Dictionary<string, string> { ["channel"] = channelId },
            cancellationToken);

        name = response.RootElement.GetProperty("ok").GetBoolean()
            && response.RootElement.TryGetProperty("channel", out var channel)
            && channel.TryGetProperty("name", out var channelName)
                ? $"#{channelName.GetString()}"
                : channelId;

        channelNameCache[channelId] = name;
        return name;
    }

    private async Task<string> GetUserNameAsync(string userId, CancellationToken cancellationToken)
    {
        if (userNameCache.TryGetValue(userId, out var name))
        {
            return name;
        }

        var response = await PostSlackApiAsync(
            "https://slack.com/api/users.info",
            configuration["Slack:BotToken"],
            new Dictionary<string, string> { ["user"] = userId },
            cancellationToken);

        name = response.RootElement.GetProperty("ok").GetBoolean()
            && response.RootElement.TryGetProperty("user", out var user)
            && user.TryGetProperty("profile", out var profile)
            && profile.TryGetProperty("display_name", out var displayName)
            && !string.IsNullOrWhiteSpace(displayName.GetString())
                ? displayName.GetString()!
                : userId;

        userNameCache[userId] = name;
        return name;
    }

    private async Task<JsonDocument> PostSlackApiAsync(
        string url,
        string? token,
        Dictionary<string, string>? form,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Slack token is not configured.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (form is not null)
        {
            request.Content = new FormUrlEncodedContent(form);
        }

        var client = httpClientFactory.CreateClient(nameof(SlackConnector));
        using var response = await client.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonDocument.Parse(content);
    }

    private static string GetSlackError(JsonDocument document)
    {
        return document.RootElement.TryGetProperty("error", out var error)
            ? error.GetString() ?? "unknown_error"
            : "unknown_error";
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var value) ? value.GetString() ?? string.Empty : string.Empty;
    }

    private static DateTime SlackTimestampToUtc(string timestamp)
    {
        var secondsText = timestamp.Split('.')[0];
        return long.TryParse(secondsText, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
            : DateTime.UtcNow;
    }

    private static string Truncate(string text, int maxLength)
    {
        return text.Length > maxLength ? text[..maxLength] : text;
    }
}

public record ConnectorTestResult(bool Success, string Message);

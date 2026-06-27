using System.Text;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using HtmlAgilityPack;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pulse.Core.Enums;
using Pulse.Infrastructure.Repositories;
using System.Threading.Channels;

namespace Pulse.Infrastructure.Connectors;

public class GmailConnector : BackgroundService, IConnectorService
{
    private const string HistoryIdKey = "gmail.last_history_id";
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(60);
    private readonly Channel<RawMessage> messageChannel;
    private readonly IConfiguration configuration;
    private readonly IServiceScopeFactory scopeFactory;
    private readonly ILogger<GmailConnector> logger;
    private GmailService? gmailService;

    public GmailConnector(
        Channel<RawMessage> messageChannel,
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory,
        ILogger<GmailConnector> logger)
    {
        this.messageChannel = messageChannel;
        this.configuration = configuration;
        this.scopeFactory = scopeFactory;
        this.logger = logger;
    }

    public bool IsConnected { get; private set; }
    public DateTime? LastSync { get; private set; }
    public string ConnectorName => "gmail";

    public Task StartAsync()
    {
        return Task.CompletedTask;
    }

    public string CreateAuthorizationUrl()
    {
        var clientId = configuration["Gmail:ClientId"] ?? string.Empty;
        var redirectUri = configuration["Gmail:RedirectUri"] ?? "http://localhost:5080/api/connectors/gmail/callback";
        var scope = Uri.EscapeDataString(GmailService.Scope.GmailReadonly);

        return "https://accounts.google.com/o/oauth2/v2/auth"
            + $"?client_id={Uri.EscapeDataString(clientId)}"
            + $"&redirect_uri={Uri.EscapeDataString(redirectUri)}"
            + "&response_type=code"
            + $"&scope={scope}"
            + "&access_type=offline"
            + "&prompt=consent";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                gmailService ??= CreateGmailService();
                if (gmailService is null)
                {
                    await Task.Delay(PollInterval, stoppingToken);
                    continue;
                }

                await PollAsync(gmailService, stoppingToken);
                IsConnected = true;
                LastSync = DateTime.UtcNow;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                logger.LogError(ex, "Gmail polling failed.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private GmailService? CreateGmailService()
    {
        var clientId = configuration["Gmail:ClientId"];
        var clientSecret = configuration["Gmail:ClientSecret"];
        var refreshToken = configuration["Gmail:RefreshToken"];

        if (string.IsNullOrWhiteSpace(clientId)
            || string.IsNullOrWhiteSpace(clientSecret)
            || string.IsNullOrWhiteSpace(refreshToken))
        {
            logger.LogInformation("Gmail connector is not configured.");
            return null;
        }

        var flow = new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow(
            new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                Scopes = new[] { GmailService.Scope.GmailReadonly }
            });

        var credential = new UserCredential(
            flow,
            "pulse-local-user",
            new Google.Apis.Auth.OAuth2.Responses.TokenResponse { RefreshToken = refreshToken });

        return new GmailService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "Pulse"
        });
    }

    private async Task PollAsync(GmailService service, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var appStateRepository = scope.ServiceProvider.GetRequiredService<IAppStateRepository>();
        var lastHistoryId = await appStateRepository.GetAsync(HistoryIdKey, cancellationToken);

        if (string.IsNullOrWhiteSpace(lastHistoryId))
        {
            var profile = await service.Users.GetProfile("me").ExecuteAsync(cancellationToken);
            if (profile.HistoryId.HasValue)
            {
                await appStateRepository.SetAsync(HistoryIdKey, profile.HistoryId.Value.ToString(), cancellationToken);
            }

            logger.LogInformation("Initialized Gmail history cursor.");
            return;
        }

        var request = service.Users.History.List("me");
        request.StartHistoryId = ulong.Parse(lastHistoryId);

        List<History> historyItems = new();
        string? pageToken = null;
        do
        {
            request.PageToken = pageToken;
            var response = await request.ExecuteAsync(cancellationToken);
            if (response.History is not null)
            {
                historyItems.AddRange(response.History);
            }

            if (response.HistoryId.HasValue)
            {
                await appStateRepository.SetAsync(HistoryIdKey, response.HistoryId.Value.ToString(), cancellationToken);
            }

            pageToken = response.NextPageToken;
        }
        while (!string.IsNullOrWhiteSpace(pageToken));

        foreach (var history in historyItems)
        {
            if (history.MessagesAdded is null)
            {
                continue;
            }

            foreach (var added in history.MessagesAdded)
            {
                if (string.IsNullOrWhiteSpace(added.Message?.Id))
                {
                    continue;
                }

                var message = await LoadMessageAsync(service, added.Message.Id, cancellationToken);
                if (message is not null)
                {
                    await messageChannel.Writer.WriteAsync(message, cancellationToken);
                }
            }
        }
    }

    private static async Task<RawMessage?> LoadMessageAsync(
        GmailService service,
        string messageId,
        CancellationToken cancellationToken)
    {
        var request = service.Users.Messages.Get("me", messageId);
        request.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
        var message = await request.ExecuteAsync(cancellationToken);

        var headers = message.Payload?.Headers ?? new List<MessagePartHeader>();
        var subject = GetHeader(headers, "Subject");
        var sender = GetHeader(headers, "From");
        var (senderName, senderEmail) = ParseSender(sender);
        var body = NormalizeBody(ExtractBody(message.Payload));

        return new RawMessage(
            MessageSource.Gmail,
            message.Id,
            subject,
            body,
            senderEmail,
            senderName,
            message.ThreadId ?? string.Empty,
            UnixMillisecondsToUtc(message.InternalDate));
    }

    private static string ExtractBody(MessagePart? part)
    {
        if (part is null)
        {
            return string.Empty;
        }

        if (!string.IsNullOrWhiteSpace(part.Body?.Data))
        {
            return DecodeBase64Url(part.Body.Data);
        }

        if (part.Parts is null)
        {
            return string.Empty;
        }

        var html = part.Parts.FirstOrDefault(child => child.MimeType == "text/html");
        var text = part.Parts.FirstOrDefault(child => child.MimeType == "text/plain");
        return ExtractBody(text) is { Length: > 0 } textBody
            ? textBody
            : ExtractBody(html);
    }

    private static string NormalizeBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return string.Empty;
        }

        var document = new HtmlDocument();
        document.LoadHtml(body);
        var text = HtmlEntity.DeEntitize(document.DocumentNode.InnerText);
        text = string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return text.Length > 3000 ? text[..3000] : text;
    }

    private static string DecodeBase64Url(string data)
    {
        var padded = data.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
        return Encoding.UTF8.GetString(Convert.FromBase64String(padded));
    }

    private static string GetHeader(IEnumerable<MessagePartHeader> headers, string name)
    {
        return headers.FirstOrDefault(header => string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase))
            ?.Value ?? string.Empty;
    }

    private static (string Name, string Email) ParseSender(string sender)
    {
        var start = sender.LastIndexOf('<');
        var end = sender.LastIndexOf('>');
        if (start >= 0 && end > start)
        {
            return (sender[..start].Trim().Trim('"'), sender[(start + 1)..end].Trim());
        }

        return (sender, sender);
    }

    private static DateTime UnixMillisecondsToUtc(long? milliseconds)
    {
        return milliseconds.HasValue
            ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds.Value).UtcDateTime
            : DateTime.UtcNow;
    }
}

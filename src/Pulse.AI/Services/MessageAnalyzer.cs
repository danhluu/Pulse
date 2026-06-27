using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;
using Pulse.Core.Enums;
using Pulse.Core.Interfaces;
using Pulse.Core.Models;

namespace Pulse.AI.Services;

public class MessageAnalyzer : IMessageAnalyzer
{
    private const string DefaultModel = "gpt-4o-mini";
    private readonly ChatClient? chatClient;
    private readonly ILogger<MessageAnalyzer> logger;

    public MessageAnalyzer(string apiKey, string? model = null, ILogger<MessageAnalyzer>? logger = null)
    {
        this.logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<MessageAnalyzer>.Instance;

        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_KEY_HERE")
        {
            this.logger.LogWarning("OpenAI API key is not configured. Returning mock analysis results.");
            return;
        }

        chatClient = new ChatClient(string.IsNullOrWhiteSpace(model) ? DefaultModel : model, apiKey);
    }

    public async Task<AnalysisResult> AnalyzeAsync(Message message, UserProfile userProfile, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(userProfile);

        if (chatClient is null)
        {
            return CreateMockAnalysis(message);
        }

        AnalyzerResponse response;
        try
        {
            var completion = await chatClient.CompleteChatAsync(
                new ChatMessage[]
                {
                    new SystemChatMessage(BuildSystemPrompt(userProfile)),
                    new UserChatMessage(BuildUserPrompt(message, userProfile))
                },
                new ChatCompletionOptions
                {
                    ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat(),
                    Temperature = 0.1f
                },
                ct);

            var json = completion.Value.Content.FirstOrDefault()?.Text;
            if (string.IsNullOrWhiteSpace(json))
            {
                logger.LogWarning("OpenAI returned an empty analysis response. Returning mock analysis for message {MessageId}.", message.Id);
                return CreateMockAnalysis(message);
            }

            response = JsonSerializer.Deserialize<AnalyzerResponse>(json, JsonOptions)
                ?? throw new InvalidOperationException("OpenAI returned an invalid analysis response.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "OpenAI analysis failed or quota is unavailable. Returning mock analysis for message {MessageId}.", message.Id);
            return CreateMockAnalysis(message);
        }

        return new AnalysisResult
        {
            Id = Guid.NewGuid(),
            MessageId = message.Id,
            IsMentioned = response.IsMentioned,
            IsActionRequired = response.IsActionRequired,
            IsFYI = response.IsFYI,
            IsWaitingForReply = response.IsWaitingForReply,
            HasRisk = response.HasRisk,
            Deadline = string.IsNullOrWhiteSpace(response.Deadline) ? null : response.Deadline,
            Priority = ParseEnum(response.Priority, Priority.Medium),
            MessageType = ParseEnum(response.MessageType, MessageType.Unknown),
            Summary = response.Summary ?? string.Empty,
            SuggestedAction = string.IsNullOrWhiteSpace(response.SuggestedAction) ? null : response.SuggestedAction,
            RelevanceScore = Math.Clamp(response.RelevanceScore, 0.0f, 1.0f),
            AnalyzedAt = DateTime.UtcNow,
            Message = message
        };
    }

    private static string BuildSystemPrompt(UserProfile userProfile)
    {
        return $$$"""
You are an AI assistant helping {userProfile.Name} ({userProfile.Email}) manage their work communications.

Your job is to analyze incoming messages and determine their relevance and required actions.

Always respond with valid JSON only, no markdown, no explanation.
""";
    }

    private static string BuildUserPrompt(Message message, UserProfile userProfile)
    {
        var name = userProfile.Name;
        var aliases = userProfile.Aliases.Count == 0 ? "None" : string.Join(", ", userProfile.Aliases);

        return $$$"""
Analyze this message for {{{name}}}:
SOURCE: {{{message.Source}}}

FROM: {{{message.SenderName}}} <{{{message.SenderEmail}}}>

CHANNEL: {{{message.ChannelOrThread}}}

SUBJECT: {{{message.Subject}}}

ALIASES: {{{aliases}}}

BODY:

{{{message.Body}}}
Answer these questions and return as JSON:

{{

"isMentioned": bool,

"isActionRequired": bool,

"isFYI": bool,

"isWaitingForReply": bool,

"hasRisk": bool,

"deadline": "string or null",

"priority": "Low|Medium|High|Critical",

"messageType": "Unknown|ActionRequired|FYI|MentionOnly|WaitingForReply|Deadline",

"summary": "1-2 sentences summarizing what this message is about and what {{{name}}} needs to know",

"suggestedAction": "string or null",

"relevanceScore": 0.0

}}
""";
    }

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback)
        where TEnum : struct, Enum
    {
        return Enum.TryParse<TEnum>(value, true, out var result) ? result : fallback;
    }

    private static AnalysisResult CreateMockAnalysis(Message message)
    {
        return new AnalysisResult
        {
            Id = Guid.NewGuid(),
            MessageId = message.Id,
            IsMentioned = true,
            IsActionRequired = true,
            IsFYI = false,
            IsWaitingForReply = false,
            HasRisk = false,
            Deadline = null,
            Priority = Priority.Medium,
            MessageType = MessageType.ActionRequired,
            Summary = "[AI unavailable - manual review needed]",
            SuggestedAction = "Review this message manually.",
            RelevanceScore = 0.5f,
            AnalyzedAt = DateTime.UtcNow,
            Message = message
        };
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private sealed class AnalyzerResponse
    {
        public bool IsMentioned { get; set; }
        public bool IsActionRequired { get; set; }
        public bool IsFYI { get; set; }
        public bool IsWaitingForReply { get; set; }
        public bool HasRisk { get; set; }
        public string? Deadline { get; set; }
        public string? Priority { get; set; }
        public string? MessageType { get; set; }
        public string? Summary { get; set; }
        public string? SuggestedAction { get; set; }
        public float RelevanceScore { get; set; }
    }
}

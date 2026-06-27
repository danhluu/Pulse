using Pulse.Core.Enums;

namespace Pulse.Core.Models;

public class AnalysisResult
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public bool IsMentioned { get; set; }
    public bool IsActionRequired { get; set; }
    public bool IsFYI { get; set; }
    public bool IsWaitingForReply { get; set; }
    public bool HasRisk { get; set; }
    public string? Deadline { get; set; }
    public Priority Priority { get; set; }
    public MessageType MessageType { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? SuggestedAction { get; set; }
    public float RelevanceScore { get; set; }
    public DateTime AnalyzedAt { get; set; }

    public Message Message { get; set; } = null!;
}

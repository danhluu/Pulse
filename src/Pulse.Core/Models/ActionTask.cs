using Pulse.Core.Enums;

namespace Pulse.Core.Models;

public class ActionTask
{
    public Guid Id { get; set; }
    public Guid? SourceMessageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; }
    public string? Deadline { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public Message? SourceMessage { get; set; }
}

using Pulse.Core.Enums;

namespace Pulse.Core.Models;

public class Message
{
    public Guid Id { get; set; }
    public MessageSource Source { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string ChannelOrThread { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public bool IsProcessed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AnalysisResult? Analysis { get; set; }
}

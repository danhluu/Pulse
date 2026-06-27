namespace Pulse.Infrastructure.Connectors;

public class ConnectorStatus
{
    public bool IsConnected { get; set; }
    public DateTime? LastSync { get; set; }
    public int MessageCount { get; set; }
    public string? Workspace { get; set; }
    public int ChannelCount { get; set; }
}

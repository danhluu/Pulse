namespace Pulse.Core.Models;

public class Contact
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SlackUserId { get; set; }
    public ContactRole Role { get; set; }
    public int MessageCount { get; set; }
    public DateTime LastContactAt { get; set; }
}

public enum ContactRole
{
    Other,
    Teammate,
    Client,
    Boss,
    VIP
}

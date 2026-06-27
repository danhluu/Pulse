namespace Pulse.Core.Models;

public class UserProfile
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Aliases { get; set; } = new();
}

namespace AP.Backend.Models;

public class UserInfo
{
    public string Username { get; set; }
    public string DiscordId { get; set; }
    public string? AvatarHash { get; set; }
    public bool IsSupporter { get; set; }
}
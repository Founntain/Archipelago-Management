namespace AP.Backend.Models;

public class UserInfo
{
    public string Username { get; set; }
    public string DiscordId { get; set; }
    public string? AvatarHash { get; set; }
    public string TetrioRole { get; set; }
    public bool IsSupporter { get; set; }
    public bool IsTetrioStaff { get; set; }
    public bool IsAdmin { get; set; }
}
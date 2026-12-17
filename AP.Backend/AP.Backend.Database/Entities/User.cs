namespace AP.Backend.Database.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string TetrioId {get; set; }
    public string TetrioRole { get; set; }

    public bool IsTetrioSupporter { get; set; }

    public Guid? SessionToken { get; set; }

    public bool IsAdmin { get; set; } = false;
    public string Games { get; set; } = string.Empty;

    public string DiscordId  { get; set; }
    public string? AvatarHash { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    public virtual ISet<Participant> Participations { get; set; } = new HashSet<Participant>();

    public bool IsTetrioStaff() => TetrioRole == "halfmod" || TetrioRole == "mod" || TetrioRole == "admin" || TetrioRole == "sysop";
}
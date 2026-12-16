namespace AP.Backend.Database.Entities;

public class Participant : BaseEntity
{
    public string? Games { get; set; }
    public string? ApWorlds { get; set; }

    public Guid UserID { get; set; }
    public Guid ArchipelagoID { get; set; }

    public virtual User User { get; set; }
    public virtual Archipelago Archipelago { get; set; }
}
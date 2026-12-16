namespace AP.Backend.Database.Entities;

public class Archipelago : BaseEntity
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime InterestCheckStart{ get; set; }
    public DateTime InterestCheckEnd{ get; set; }
    public DateTime StartDate { get; set; }

    public string? Password { get; set; }

    public bool IsStarted { get; set; }
    public bool IsFinished { get; set; }

    public virtual ISet<Participant> Participants { get; set; } = new HashSet<Participant>();
}
namespace AP.Backend.Database.Entities;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

}
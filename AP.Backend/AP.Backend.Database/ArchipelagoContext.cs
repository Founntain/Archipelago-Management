using AP.Backend.Database.Configurations;
using AP.Backend.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace AP.Backend.Database;

public class ArchipelagoContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Archipelago> Archipelagoes { get; set; }
    public DbSet<Participant> Participants { get; set; }

    public ArchipelagoContext()
    {

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlite("Data Source=database.db");
        optionsBuilder.UseLazyLoadingProxies();

        optionsBuilder.EnableSensitiveDataLogging().LogTo(Console.WriteLine);
        optionsBuilder.LogTo(Console.WriteLine);
        optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Error);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new UserConfiguration());
        builder.ApplyConfiguration(new ArchipelagoConfiguration());
        builder.ApplyConfiguration(new ParticipantConfiguration());
    }
}
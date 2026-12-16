using AP.Backend.Database.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AP.Backend.Database.Configurations;

public class ArchipelagoConfiguration : BaseConfiguration<Archipelago>
{
    public override void Configure(EntityTypeBuilder<Archipelago> builder)
    {
        base.Configure(builder);

        builder.HasMany(x => x.Participants).WithOne(x => x.Archipelago).HasForeignKey(x => x.ArchipelagoID);
    }
}
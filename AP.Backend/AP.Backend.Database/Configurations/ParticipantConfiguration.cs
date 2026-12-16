using AP.Backend.Database.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AP.Backend.Database.Configurations;

public class ParticipantConfiguration : BaseConfiguration<Participant>
{
    public override void Configure(EntityTypeBuilder<Participant> builder)
    {
        base.Configure(builder);

        builder.HasOne(x => x.User).WithMany(x => x.Participations).HasForeignKey(x => x.UserID);
        builder.HasOne(x => x.Archipelago).WithMany(x => x.Participants).HasForeignKey(x => x.ArchipelagoID);
    }
}
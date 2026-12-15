using AP.Backend.Database.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AP.Backend.Database.Configurations;

public class UserConfiguration : BaseConfiguration<User>
{
    public override void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);

        builder.HasMany(x => x.Archipelagos).WithMany(x => x.Participants);
    }
}
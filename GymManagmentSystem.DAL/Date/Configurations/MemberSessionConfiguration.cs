

using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.DAL.Date.Configurations;

public class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
{
    public void Configure(EntityTypeBuilder<MemberSession> builder)
    {
        builder.Ignore(x => x.id);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");
        builder.HasKey(x => new { x.MemberId,x.SessionId });

    }
}


using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.DAL.Date.Configurations
{
    public class TrainerConfigurations : GymUserConfiguration<Trainer>
    {
        
            public new void Configure(EntityTypeBuilder<Trainer> builder)

        {
            builder.Property(x => x.CreatedAt)
                .HasColumnName("HiringDATE")
                .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    
    }
}

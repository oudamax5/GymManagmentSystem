using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagmentSystem.DAL.Date.Configurations
{
    public class PlanConfiguration:IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.Name)
                    .HasColumnType("Varchar")
                    .HasMaxLength(50);
            builder.Property(x => x.Decription)
                    .HasMaxLength(200);
            builder.Property(x => x.Price)
                    .HasPrecision(10, 2);
            builder.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("PlanDurationCheck",
                    "DurationDays Between 1 and 365");

            });

        }
    }
}

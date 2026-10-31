

using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.DAL.Date.Configurations;

public class CategoryConfigurations : IEntityTypeConfiguration<Category>
{
    public  void Configure(EntityTypeBuilder<Category> builder)

    {
        builder.Property(x => x.CategoryName)
                 .HasMaxLength(30);
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.HasData(
            new Category {id = 1 , CategoryName = "strength" },
            new Category {id = 2 , CategoryName = "Cardio" },
            new Category {id = 3 , CategoryName = "yoga" },
            new Category {id = 4 , CategoryName = "Boxing" },
            new Category {id = 5 , CategoryName = "CrossFit" });
    }
}
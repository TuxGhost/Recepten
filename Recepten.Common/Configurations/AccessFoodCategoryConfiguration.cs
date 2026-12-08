using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recepten.Common.Entities;

namespace Recepten.Common.Configurations;

public class AccessFoodCategoryConfiguration : IEntityTypeConfiguration<FoodCategory>
{
    public void Configure(EntityTypeBuilder<FoodCategory> builder)
    {        
        builder.HasKey(e => e.FoodCategoryId).HasName("PrimaryKey");

        builder.ToTable("Food Categories");

        builder.Property(e => e.FoodCategoryId)
            .HasAnnotation("Jet:Identity", "($7, $1)")
            .HasAnnotation("Jet:IdentityIncrement", 1)
            .HasAnnotation("Jet:IdentitySeed", 7)
            .HasColumnType("counter")
            .HasColumnName("FoodCategoryID");
        builder.Property(e => e.FoodCategory1)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("FoodCategory");        
    }
}

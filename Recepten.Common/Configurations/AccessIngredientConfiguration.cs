using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recepten.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recepten.Common.Configurations;

public class AccessIngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.HasKey(e => e.IngredientId).HasName("PrimaryKey");
        builder.Property(e => e.IngredientId)
            .HasAnnotation("Jet:Identity", "($46, $1)")
            .HasAnnotation("Jet:IdentityIncrement", 1)
            .HasAnnotation("Jet:IdentitySeed", 46)
            .HasColumnType("counter")
            .HasColumnName("IngredientID");
        builder.Property(e => e.Ingredient1)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("Ingredient");
    }
}

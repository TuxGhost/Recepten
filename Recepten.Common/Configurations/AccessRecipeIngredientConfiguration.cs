using Microsoft.EntityFrameworkCore;
using Recepten.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recepten.Common.Configurations;

public class AccessRecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.HasKey(e => e.RecipeIngredientId).HasName("PrimaryKey");

        builder.ToTable("Recipe Ingredients");

        builder.HasIndex(e => e.IngredientId, "IngredientID");

        builder.HasIndex(e => e.RecipeId, "RecipeID");

        builder.Property(e => e.RecipeIngredientId)
            .HasAnnotation("Jet:Identity", "($54, $1)")
            .HasAnnotation("Jet:IdentityIncrement", 1)
            .HasAnnotation("Jet:IdentitySeed", 54)
            .HasColumnType("counter")
            .HasColumnName("RecipeIngredientID");
        builder.Property(e => e.Comments).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.IngredientId)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("IngredientID");
        builder.Property(e => e.Quantity).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.RecipeId)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("RecipeID");

        builder.HasOne(d => d.Ingredient).WithMany(p => p.RecipeIngredients)
            .HasForeignKey(d => d.IngredientId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("Reference");

        builder.HasOne(d => d.Recipe).WithMany(p => p.RecipeIngredients)
            .HasForeignKey(d => d.RecipeId)
            .HasConstraintName("Reference1");
    }

}

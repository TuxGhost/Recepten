using Microsoft.EntityFrameworkCore;
using Recepten.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recepten.Common.Configurations;

public class AccessRecipeConfiguration : IEntityTypeConfiguration<Recipe>
{ 
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(e => e.RecipeId).HasName("PrimaryKey");

        builder.HasIndex(e => e.FoodCategoryId, "FoodCategoryID");

        builder.HasIndex(e => e.RecipeName, "RecipeName");

        builder.Property(e => e.RecipeId)
            .HasAnnotation("Jet:Identity", "($13, $1)")
            .HasAnnotation("Jet:IdentityIncrement", 1)
            .HasAnnotation("Jet:IdentitySeed", 13)
            .HasColumnType("counter")
            .HasColumnName("RecipeID");
        builder.Property(e => e.CaloriesPerServing).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.FoodCategoryId)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("FoodCategoryID");
        builder.Property(e => e.Ingredients).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Instructions).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Notes).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.NumberofServings).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.NutritionalInformation).HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.RecipeDescription)
            .HasMaxLength(255)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.RecipeName)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Source)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.TimeToPrepare)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Utensils)
            .HasMaxLength(255)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Vegetarian)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnType("bit");
        builder.Property(e => e.WhichMeal)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)");

        builder.HasOne(d => d.FoodCategory).WithMany(p => p.Recipes)
            .HasForeignKey(d => d.FoodCategoryId)
            .HasConstraintName("Reference2");
    }
}

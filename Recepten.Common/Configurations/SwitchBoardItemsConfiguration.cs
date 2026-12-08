using Microsoft.EntityFrameworkCore;
using Recepten.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recepten.Common.Configurations;

public class SwitchBoardItemsConfiguration : IEntityTypeConfiguration<SwitchboardItem>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<SwitchboardItem> builder)
    {
        builder.HasKey(e => new { e.SwitchboardId, e.ItemNumber }).HasName("PrimaryKey");
        builder.ToTable("Switchboard Items");
        builder.Property(e => e.SwitchboardId)
            .HasDefaultValue(0)
            .HasAnnotation("Jet:Identity", "($, $)")
            .HasColumnName("SwitchboardID");
        builder.Property(e => e.ItemNumber)
            .HasDefaultValue((short)0)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Argument)
            .HasMaxLength(50)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.Command)
            .HasDefaultValue((short)0)
            .HasAnnotation("Jet:Identity", "($, $)");
        builder.Property(e => e.ItemText)
            .HasMaxLength(255)
            .HasAnnotation("Jet:Identity", "($, $)");
    }
}

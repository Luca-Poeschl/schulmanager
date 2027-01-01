using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subject");
        builder.HasKey(f => f.SubjectId);
        builder.Property(f => f.Name).HasMaxLength(45).IsRequired();
        builder.HasIndex(f => f.Name).IsUnique();
        builder.Property(f => f.Abbreviation).HasMaxLength(45).IsRequired();
        builder.HasIndex(f => f.Abbreviation).IsUnique();
        builder.Property(f => f.Color).HasMaxLength(6);
    }
}
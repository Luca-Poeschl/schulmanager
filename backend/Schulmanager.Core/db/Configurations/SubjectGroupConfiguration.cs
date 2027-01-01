using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class SubjectGroupConfiguration : IEntityTypeConfiguration<SubjectGroup>
{
    public void Configure(EntityTypeBuilder<SubjectGroup> builder)
    {
        builder.ToTable("Subject_Group");
        builder.HasKey(k => k.SubjectGroupId);
        builder.Property(k => k.Name).HasMaxLength(45).IsRequired();
        builder.Property(k => k.Description).HasMaxLength(100);
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class SchoolyearConfiguration : IEntityTypeConfiguration<Schoolyear>
{
    public void Configure(EntityTypeBuilder<Schoolyear> builder)
    {
        builder.ToTable("Schoolyear");
        builder.HasKey(s => s.SchoolyearId);
        builder.Property(s => s.Description).HasMaxLength(7).IsRequired();
    }
}
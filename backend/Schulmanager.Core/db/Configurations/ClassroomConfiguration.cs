using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
{
    public void Configure(EntityTypeBuilder<Classroom> builder)
    {
        builder.ToTable("Classroom");
        builder.HasKey(r => r.ClassroomId);
        builder.HasIndex(r => r.Number).IsUnique();
        builder.Property(r => r.Name).HasMaxLength(45);
    }
}
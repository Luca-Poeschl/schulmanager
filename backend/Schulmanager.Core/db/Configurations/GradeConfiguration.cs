using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        builder.ToTable("Grade");
        builder.HasKey(f => new { SchuelerId = f.StudentId, PruefungId = f.TestId });
        
        builder
            .HasOne(f => f.Student)
            .WithMany(f => f.Grades)
            .HasForeignKey(f => f.StudentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(f => f.Test)
            .WithMany(k => k.Grades)
            .HasForeignKey(f => f.TestId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
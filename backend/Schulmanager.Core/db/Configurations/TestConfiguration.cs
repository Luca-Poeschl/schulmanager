using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class TestConfiguration : IEntityTypeConfiguration<Test>
{
    public void Configure(EntityTypeBuilder<Test> builder)
    {
        builder.ToTable("Test");
        builder.HasKey(p => p.TestId);

        builder
            .HasOne(p => p.Subject)
            .WithMany(f => f.Tests)
            .HasForeignKey(p => p.SubjectId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(p => p.Class)
            .WithMany(f => f.Tests)
            .HasForeignKey(p => p.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(p => p.Teacher)
            .WithMany(f => f.Tests)
            .HasForeignKey(p => p.TeacherId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(p => p.Classroom)
            .WithMany(f => f.Tests)
            .HasForeignKey(p => p.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(t => t.Schoolyear)
            .WithMany(s => s.Tests)
            .HasForeignKey(t => t.SchoolyearId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
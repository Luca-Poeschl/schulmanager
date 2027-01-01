using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class SubjectClassConfiguration : IEntityTypeConfiguration<SubjectClass>
{
    public void Configure(EntityTypeBuilder<SubjectClass> builder)
    {
        builder.ToTable("Subject_Class");
        builder.HasKey(f => new { ClassId = f.ClassId, SubjectId = f.SubjectId, SchoolYear = f.SchoolyearId });
        
        builder
            .HasOne(f => f.Subject)
            .WithMany(f => f.SubjectClasses)
            .HasForeignKey(f => f.SubjectId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(f => f.Class)
            .WithMany(k => k.SubjectClasses)
            .HasForeignKey(f => f.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(f => f.SubjectGroup)
            .WithMany(k => k.SubjectClasses)
            .HasForeignKey(f => f.SubjectGroupId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(f => f.Schoolyear)
            .WithMany(f => f.SubjectClasses)
            .HasForeignKey(f => f.SchoolyearId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
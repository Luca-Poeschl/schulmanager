using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class SubstitutionConfiguration : IEntityTypeConfiguration<Substitution>
{
    public void Configure(EntityTypeBuilder<Substitution> builder)
    {
        builder.ToTable("Substitution");
        builder.HasKey(s => s.SubstitutionId);
        
        builder
            .HasOne(u => u.Subject)
            .WithMany(f => f.Substitutions)
            .HasForeignKey(u => u.SubjectId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Class)
            .WithMany(f => f.Substitutions)
            .HasForeignKey(u => u.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Classroom)
            .WithMany(f => f.Substitutions)
            .HasForeignKey(u => u.ClassroomId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Teacher)
            .WithMany(f => f.Substitutions)
            .HasForeignKey(u => u.TeacherId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Hour)
            .WithMany(f => f.Substitutions)
            .HasForeignKey(u => u.HourId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
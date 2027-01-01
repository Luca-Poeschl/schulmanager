using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lesson");
        builder.HasKey(s => s.LessonId);
        
        builder
            .HasOne(u => u.Subject)
            .WithMany(f => f.Lessons)
            .HasForeignKey(u => u.SubjectId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Classroom)
            .WithMany(f => f.Lessons)
            .HasForeignKey(u => u.ClassroomId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Teacher)
            .WithMany(f => f.Lessons)
            .HasForeignKey(u => u.TeacherId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Hour)
            .WithMany(f => f.Lessons)
            .HasForeignKey(u => u.HourId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(u => u.Timetable)
            .WithMany(f => f.Lessons)
            .HasForeignKey(u => u.TimetableId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
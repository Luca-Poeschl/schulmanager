using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student");
        builder.HasKey(s => s.StudentId);
        
        builder
            .HasOne(s => s.Class)
            .WithMany(k => k.Students)
            .HasForeignKey(s => s.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(s => s.User)
            .WithMany(u => u.Students)
            .HasForeignKey(s => s.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teacher");
        builder.HasKey(l => l.TeacherId);
        builder.Property(l => l.Abbreviation).HasMaxLength(10).IsRequired();
        builder.HasIndex(l => l.Abbreviation).IsUnique();
        
        builder
            .HasOne(t => t.User)
            .WithMany(u => u.Teachers)
            .HasForeignKey(t => t.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
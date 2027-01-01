using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class TimetableConfiguration : IEntityTypeConfiguration<Timetable>
{
    public void Configure(EntityTypeBuilder<Timetable> builder)
    {
        builder.ToTable("Timetable");
        builder.HasKey(s => s.TimetableId);
        
        builder
            .HasOne(u => u.Class)
            .WithMany(f => f.Timetables)
            .HasForeignKey(u => u.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
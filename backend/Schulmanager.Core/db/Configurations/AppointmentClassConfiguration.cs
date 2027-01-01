using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class AppointmentClassConfiguration : IEntityTypeConfiguration<AppointmentClass>
{
    public void Configure(EntityTypeBuilder<AppointmentClass> builder)
    {
        builder.ToTable("Appointment_Class");
        builder.HasKey(f => new { TerminId = f.AppointmentId, KlasseId = f.ClassId });
        
        builder
            .HasOne(f => f.Class)
            .WithMany(f => f.AppointmentClasses)
            .HasForeignKey(f => f.ClassId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(f => f.Appointment)
            .WithMany(k => k.AppointmentClasses)
            .HasForeignKey(f => f.AppointmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
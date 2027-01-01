using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");
        builder.HasKey(l => l.UserId);
        builder.Property(l => l.FirstName).HasMaxLength(45).IsRequired();
        builder.Property(l => l.LastName).HasMaxLength(45).IsRequired();
        builder.Property(l => l.LastSeen).IsRequired();
        builder.Property(s => s.Username).HasMaxLength(45).IsRequired();
        builder.HasIndex(s => s.Username).IsUnique();
    }
}
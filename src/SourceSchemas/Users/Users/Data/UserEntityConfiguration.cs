using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CsSeminar.Users.Users.Data;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Name).IsRequired().HasMaxLength(128);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(32);
        builder.Property(u => u.Avatar).IsRequired().HasMaxLength(512);
        builder.Property(u => u.Bio).HasMaxLength(256);
        builder.Property(u => u.Location).HasMaxLength(128);
        builder.HasIndex(u => u.Username).IsUnique();
    }
}

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CsSeminar.Newsfeed.Posts.Data;

public class PostEntityConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.AuthorId).IsRequired();
        builder.Property(p => p.Text).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.ImageUrl).HasMaxLength(512);
        builder.Property(p => p.ImageCaption).HasMaxLength(256);
        builder.HasIndex(p => p.CreatedAt);
    }
}

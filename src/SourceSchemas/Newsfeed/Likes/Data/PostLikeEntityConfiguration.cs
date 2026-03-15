using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CsSeminar.Newsfeed.Likes.Data;

public class PostLikeEntityConfiguration : IEntityTypeConfiguration<PostLike>
{
    public void Configure(EntityTypeBuilder<PostLike> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.PostId).IsRequired();
        builder.Property(l => l.UserId).IsRequired();
        builder.HasIndex(l => new { l.PostId, l.UserId }).IsUnique();
        builder.HasOne(l => l.Post)
            .WithMany(p => p.Likes)
            .HasForeignKey(l => l.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

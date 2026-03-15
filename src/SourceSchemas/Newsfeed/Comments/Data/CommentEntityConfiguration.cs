using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CsSeminar.Newsfeed.Comments.Data;

public class CommentEntityConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.PostId).IsRequired();
        builder.Property(c => c.AuthorId).IsRequired();
        builder.Property(c => c.Text).IsRequired().HasMaxLength(1000);
        builder.HasIndex(c => c.PostId);
        builder.HasOne(c => c.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

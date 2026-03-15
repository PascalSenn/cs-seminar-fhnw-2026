namespace CsSeminar.Newsfeed.Posts.Models;

public class Post
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public string Text { get; set; } = default!;
    public string? ImageUrl { get; set; }
    public string? ImageCaption { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<PostLike> Likes { get; set; } = [];
}

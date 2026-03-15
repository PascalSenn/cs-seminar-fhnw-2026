namespace CsSeminar.Newsfeed.Likes.Models;

public class PostLike
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Post Post { get; set; } = default!;
}

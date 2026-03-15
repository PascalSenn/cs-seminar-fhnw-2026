namespace CsSeminar.Newsfeed.Comments.Models;

public class Comment
{
    [ID]
    public int Id { get; set; }
    public int PostId { get; set; }
    public int AuthorId { get; set; }
    public string Text { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int LikeCount { get; set; }
    public Post Post { get; set; } = default!;
}

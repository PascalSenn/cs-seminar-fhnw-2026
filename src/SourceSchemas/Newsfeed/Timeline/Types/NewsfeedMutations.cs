namespace CsSeminar.Newsfeed.Timeline.Types;

[MutationType]
public static partial class NewsfeedMutations
{
    public static async Task<Post> CreatePost(
        int authorId,
        string text,
        string? imageUrl,
        string? imageCaption,
        NewsfeedContext context,
        CancellationToken cancellationToken)
    {
        var post = new Post
        {
            AuthorId = authorId,
            Text = text,
            ImageUrl = imageUrl,
            ImageCaption = imageCaption,
        };

        await context.Posts.AddAsync(post, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return post;
    }

    public static async Task<Comment> AddComment(
        int postId,
        int authorId,
        string text,
        NewsfeedContext context,
        CancellationToken cancellationToken)
    {
        var comment = new Comment
        {
            PostId = postId,
            AuthorId = authorId,
            Text = text,
        };

        await context.Comments.AddAsync(comment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return comment;
    }
}

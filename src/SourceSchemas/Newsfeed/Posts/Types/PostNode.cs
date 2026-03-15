using GreenDonut.Data;
using HotChocolate.Types.Pagination;

namespace CsSeminar.Newsfeed.Posts.Types;

[ObjectType<Post>]
public static partial class PostNode
{
    /// <summary>
    /// Replace AuthorId FK with a User federation reference.
    /// </summary>
    [BindMember(nameof(Post.AuthorId))]
    public static User GetAuthor([Parent] Post post)
        => new(post.AuthorId);

    /// <summary>
    /// Resolve likes as User federation references.
    /// </summary>
    public static async Task<IEnumerable<User>> GetLikes(
        [Parent] Post post,
        ILikesByPostIdDataLoader likesByPostId,
        CancellationToken cancellationToken)
    {
        var likes = await likesByPostId.LoadAsync(post.Id, cancellationToken);
        return likes?.Select(l => new User(l.UserId)) ?? [];
    }

    /// <summary>
    /// Paginated comments connection.
    /// </summary>
    [UsePaging(ConnectionName = "PostComments")]
    public static async Task<Connection<Comment>> GetComments(
        [Parent] Post post,
        PagingArguments pagingArgs,
        ICommentsByPostIdDataLoader commentsByPostId,
        CancellationToken cancellationToken)
        => await commentsByPostId
            .With(pagingArgs)
            .LoadAsync(post.Id, cancellationToken)
            .ToConnectionAsync();
}

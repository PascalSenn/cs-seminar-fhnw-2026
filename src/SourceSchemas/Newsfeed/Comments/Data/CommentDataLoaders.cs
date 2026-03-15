using GreenDonut.Data;

namespace CsSeminar.Newsfeed.Comments.Data;

internal static class CommentDataLoaders
{
    [DataLoader]
    public static async Task<Dictionary<int, Comment>> GetCommentByIdAsync(
        IReadOnlyList<int> ids,
        NewsfeedContext context,
        CancellationToken cancellationToken)
        => await context.Comments
            .Where(t => ids.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

    [DataLoader]
    public static async Task<Dictionary<int, Page<Comment>>> GetCommentsByPostIdAsync(
        IReadOnlyList<int> postIds,
        PagingArguments pagingArgs,
        NewsfeedContext context,
        CancellationToken cancellationToken)
        => await context.Comments
            .Where(c => postIds.Contains(c.PostId))
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ToBatchPageAsync(c => c.PostId, pagingArgs, cancellationToken);
}

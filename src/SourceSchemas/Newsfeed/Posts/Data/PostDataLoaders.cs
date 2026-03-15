namespace CsSeminar.Newsfeed.Posts.Data;

internal static class PostDataLoaders
{
    [DataLoader]
    public static async Task<Dictionary<int, Post>> GetPostByIdAsync(
        IReadOnlyList<int> ids,
        NewsfeedContext context,
        CancellationToken cancellationToken)
        => await context.Posts
            .Include(p => p.Comments)
            .Include(p => p.Likes)
            .Where(t => ids.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);
}

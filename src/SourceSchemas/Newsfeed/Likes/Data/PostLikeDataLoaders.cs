namespace CsSeminar.Newsfeed.Likes.Data;

internal static class PostLikeDataLoaders
{
    [DataLoader]
    public static async Task<Dictionary<int, PostLike[]>> GetLikesByPostIdAsync(
        IReadOnlyList<int> postIds,
        NewsfeedContext context,
        CancellationToken cancellationToken)
        => await context.PostLikes
            .Where(l => postIds.Contains(l.PostId))
            .GroupBy(l => l.PostId)
            .ToDictionaryAsync(
                g => g.Key,
                g => g.ToArray(),
                cancellationToken);
}

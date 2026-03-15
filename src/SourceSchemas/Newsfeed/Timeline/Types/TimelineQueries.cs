using GreenDonut.Data;
using HotChocolate.Types.Pagination;

namespace CsSeminar.Newsfeed.Timeline.Types;

[QueryType]
public static partial class TimelineQueries
{
    [Lookup, NodeResolver]
    public static async Task<Post?> GetPostById(
        int id,
        IPostByIdDataLoader postById,
        CancellationToken cancellationToken)
        => await postById.LoadAsync(id, cancellationToken);

    /// <summary>
    /// Internal lookup for User entity resolution (federation).
    /// Allows the gateway to resolve User references from this subgraph.
    /// </summary>
    [Lookup, Internal]
    public static User GetUserById([ID<User>] int id)
        => new(id);

    /// <summary>
    /// Main timeline query with cursor-based pagination.
    /// Returns posts ordered by creation date (newest first).
    /// </summary>
    [UsePaging]
    public static async Task<Connection<Post>> GetTimeline(
        PagingArguments pagingArgs,
        NewsfeedContext context,
        CancellationToken cancellationToken)
        => await context.Posts
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToPageAsync(pagingArgs, cancellationToken)
            .ToConnectionAsync();
}

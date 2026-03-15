using CsSeminar.Users.Data;
using GreenDonut.Data;
using HotChocolate.Types.Pagination;

namespace CsSeminar.Users.Users.Types;

[QueryType]
public static partial class UserQueries
{
    [Lookup, NodeResolver]
    public static async Task<User?> GetUserById(
        int id,
        IUserByIdDataLoader userById,
        CancellationToken cancellationToken)
        => await userById.LoadAsync(id, cancellationToken);

    [Lookup]
    public static async Task<User?> GetUserByUsername(
        string username,
        IUserByUsernameDataLoader userByUsername,
        CancellationToken cancellationToken)
        => await userByUsername.LoadAsync(username, cancellationToken);

    [UsePaging]
    public static async Task<Connection<User>> GetUsers(
        PagingArguments pagingArgs,
        UserContext context,
        CancellationToken cancellationToken)
        => await context.Users
            .OrderBy(t => t.Name)
            .ThenBy(t => t.Id)
            .ToPageAsync(pagingArgs, cancellationToken)
            .ToConnectionAsync();
}

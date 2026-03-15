using CsSeminar.Users.Data;

namespace CsSeminar.Users.Users.Data;

internal static class UserDataLoaders
{
    [DataLoader]
    public static async Task<Dictionary<int, User>> GetUserByIdAsync(
        IReadOnlyList<int> ids,
        UserContext context,
        CancellationToken cancellationToken)
        => await context.Users
            .Where(t => ids.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

    [DataLoader]
    public static async Task<Dictionary<string, User>> GetUserByUsernameAsync(
        IReadOnlyList<string> usernames,
        UserContext context,
        CancellationToken cancellationToken)
        => await context.Users
            .Where(t => usernames.Contains(t.Username))
            .ToDictionaryAsync(t => t.Username, cancellationToken);
}

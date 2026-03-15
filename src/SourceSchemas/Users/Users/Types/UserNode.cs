namespace CsSeminar.Users.Users.Types;

[ObjectType<User>]
public static partial class UserNode
{
    [Shareable]
    public static string GetName([Parent] User user)
        => user.Name;

    [Shareable]
    public static string GetAvatar([Parent] User user)
        => user.Avatar;
}

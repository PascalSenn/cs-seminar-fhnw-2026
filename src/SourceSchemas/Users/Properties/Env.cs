namespace CsSeminar.Users.Properties;

public static class Env
{
    public const string UsersApi = "users-api";

    public const string UsersDb = "users-db";

    public static string Version => typeof(Env).Assembly.GetName().Version?.ToString() ?? "0.0.0";
}

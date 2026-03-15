namespace CsSeminar.Newsfeed.Properties;

public static class Env
{
    public const string NewsfeedApi = "newsfeed-api";

    public const string NewsfeedDb = "newsfeed-db";

    public static string Version => typeof(Env).Assembly.GetName().Version?.ToString() ?? "0.0.0";
}

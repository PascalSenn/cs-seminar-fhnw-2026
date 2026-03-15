var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults(Env.NewsfeedApi, Env.Version)
    .AddNpgsqlDbContext<NewsfeedContext>(Env.NewsfeedDb);

builder.Services.AddCors();

builder
    .AddGraphQL(Env.NewsfeedApi)
    .AddDefaultSettings()
    .AddNewsfeedTypes()
    .AddWarmupTask(NewsfeedContext.SeedDataAsync, skipIf: args.IsGraphQLCommand());

var app = builder.Build();

app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.MapGraphQL();

var postsApi = app.MapGroup("/api/posts");

postsApi.MapGet("/", async (NewsfeedContext db) =>
    await db.Posts
        .OrderByDescending(p => p.CreatedAt)
        .Select(p => new
        {
            p.Id,
            p.AuthorId,
            p.Text,
            p.ImageUrl,
            p.ImageCaption,
            p.CreatedAt,
            LikeCount = p.Likes.Count,
            CommentCount = p.Comments.Count,
        })
        .ToListAsync());

postsApi.MapGet("/{id:int}", async (int id, NewsfeedContext db) =>
    await db.Posts
        .Where(p => p.Id == id)
        .Select(p => new
        {
            p.Id,
            p.AuthorId,
            p.Text,
            p.ImageUrl,
            p.ImageCaption,
            p.CreatedAt,
            LikeUserIds = p.Likes.Select(l => l.UserId).ToList(),
            CommentCount = p.Comments.Count,
        })
        .FirstOrDefaultAsync() is { } post
            ? Results.Ok(post)
            : Results.NotFound());

postsApi.MapGet("/{id:int}/comments", async (int id, NewsfeedContext db) =>
    await db.Comments
        .Where(c => c.PostId == id)
        .OrderBy(c => c.CreatedAt)
        .Select(c => new
        {
            c.Id,
            c.AuthorId,
            c.Text,
            c.CreatedAt,
            c.LikeCount,
        })
        .ToListAsync());

postsApi.MapPost("/", async (CreatePostRequest request, NewsfeedContext db) =>
{
    var post = new Post
    {
        AuthorId = request.AuthorId,
        Text = request.Text,
        ImageUrl = request.ImageUrl,
        ImageCaption = request.ImageCaption,
    };
    await db.Posts.AddAsync(post);
    await db.SaveChangesAsync();
    return Results.Created($"/api/posts/{post.Id}",
        new { post.Id, post.AuthorId, post.Text, post.ImageUrl, post.ImageCaption, post.CreatedAt });
});

postsApi.MapPost("/{id:int}/comments", async (int id, AddCommentRequest request, NewsfeedContext db) =>
{
    var comment = new Comment
    {
        PostId = id,
        AuthorId = request.AuthorId,
        Text = request.Text,
    };
    await db.Comments.AddAsync(comment);
    await db.SaveChangesAsync();
    return Results.Created($"/api/posts/{id}/comments/{comment.Id}",
        new { comment.Id, comment.AuthorId, comment.Text, comment.CreatedAt, comment.LikeCount });
});

app.RunWithGraphQLCommands(args);

// Request DTOs (top-level statements, declared at bottom)
record CreatePostRequest(int AuthorId, string Text, string? ImageUrl, string? ImageCaption);
record AddCommentRequest(int AuthorId, string Text);

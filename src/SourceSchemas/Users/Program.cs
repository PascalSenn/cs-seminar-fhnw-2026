var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults(Env.UsersApi, Env.Version)
    .AddNpgsqlDbContext<UserContext>(Env.UsersDb);

builder.Services.AddCors();

builder
    .AddGraphQL(Env.UsersApi)
    .AddDefaultSettings()
    .AddUserTypes()
    .AddWarmupTask(UserContext.SeedDataAsync, skipIf: args.IsGraphQLCommand());

var app = builder.Build();

app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.MapGraphQL();

// REST API - deliberately simple endpoints to demonstrate N+1 problem
var usersApi = app.MapGroup("/api/users");

usersApi.MapGet("/", async (UserContext db) =>
    await db.Users
        .OrderBy(u => u.Name)
        .Select(u => new
        {
            u.Id,
            u.Name,
            u.Username,
            u.Avatar,
            u.Bio,
            u.Location,
            u.CreatedAt,
        })
        .ToListAsync());

usersApi.MapGet("/{id:int}", async (int id, UserContext db) =>
    await db.Users.FindAsync(id) is { } user
        ? Results.Ok(new
        {
            user.Id,
            user.Name,
            user.Username,
            user.Avatar,
            user.Bio,
            user.Location,
            user.CreatedAt,
        })
        : Results.NotFound());

app.RunWithGraphQLCommands(args);

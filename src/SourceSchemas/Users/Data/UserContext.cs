using CsSeminar.Users.Users.Models;
using HotChocolate.Execution;

namespace CsSeminar.Users.Data;

public class UserContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserContext).Assembly);
    }

    public static async Task SeedDataAsync(
        IRequestExecutor executor,
        CancellationToken cancellationToken = default)
    {
        var services = executor.Schema.Services.GetRootServiceProvider();

        await using var scope = services.CreateAsyncScope();
        await using var context = scope.ServiceProvider.GetRequiredService<UserContext>();

        if (await context.Database.EnsureCreatedAsync(cancellationToken))
        {
            await context.Users.AddRangeAsync(SeedUsers());
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static List<User> SeedUsers() =>
    [
        new() { Name = "Alice Johnson", Username = "@alice", Avatar = "https://randomuser.me/api/portraits/women/1.jpg", Bio = "Coffee enthusiast and tech lover", Location = "San Francisco, CA" },
        new() { Name = "Bob Smith", Username = "@bob", Avatar = "https://randomuser.me/api/portraits/men/2.jpg", Bio = "Full-stack developer", Location = "New York, NY" },
        new() { Name = "Carol Williams", Username = "@carol", Avatar = "https://randomuser.me/api/portraits/women/3.jpg", Bio = "UX designer by day, gamer by night", Location = "Austin, TX" },
        new() { Name = "David Brown", Username = "@david", Avatar = "https://randomuser.me/api/portraits/men/4.jpg", Bio = "Open source contributor", Location = "Seattle, WA" },
        new() { Name = "Eva Martinez", Username = "@eva", Avatar = "https://randomuser.me/api/portraits/women/5.jpg", Bio = "Data scientist", Location = "Chicago, IL" },
        new() { Name = "Frank Davis", Username = "@frank", Avatar = "https://randomuser.me/api/portraits/men/6.jpg", Bio = "DevOps engineer", Location = "Denver, CO" },
        new() { Name = "Grace Wilson", Username = "@grace", Avatar = "https://randomuser.me/api/portraits/women/7.jpg", Bio = "Product manager", Location = "Boston, MA" },
        new() { Name = "Henry Taylor", Username = "@henry", Avatar = "https://randomuser.me/api/portraits/men/8.jpg", Bio = "Backend architect", Location = "Portland, OR" },
        new() { Name = "Iris Anderson", Username = "@iris", Avatar = "https://randomuser.me/api/portraits/women/9.jpg", Bio = "Mobile developer", Location = "Miami, FL" },
        new() { Name = "Jack Thomas", Username = "@jack", Avatar = "https://randomuser.me/api/portraits/men/10.jpg", Bio = "Security researcher", Location = "Washington, DC" },
        new() { Name = "Karen Jackson", Username = "@karen", Avatar = "https://randomuser.me/api/portraits/women/11.jpg", Bio = "Cloud architect", Location = "Atlanta, GA" },
        new() { Name = "Leo White", Username = "@leo", Avatar = "https://randomuser.me/api/portraits/men/12.jpg", Bio = "AI enthusiast", Location = "San Diego, CA" },
        new() { Name = "Maria Harris", Username = "@maria", Avatar = "https://randomuser.me/api/portraits/women/13.jpg", Bio = "Frontend specialist", Location = "Philadelphia, PA" },
        new() { Name = "Nathan Clark", Username = "@nathan", Avatar = "https://randomuser.me/api/portraits/men/14.jpg", Bio = "Startup founder", Location = "Nashville, TN" },
        new() { Name = "Olivia Lewis", Username = "@olivia", Avatar = "https://randomuser.me/api/portraits/women/15.jpg", Bio = "Technical writer", Location = "Minneapolis, MN" },
        new() { Name = "Paul Robinson", Username = "@paul", Avatar = "https://randomuser.me/api/portraits/men/16.jpg", Bio = "Database administrator", Location = "Dallas, TX" },
        new() { Name = "Quinn Walker", Username = "@quinn", Avatar = "https://randomuser.me/api/portraits/women/17.jpg", Bio = "QA engineer", Location = "Phoenix, AZ" },
        new() { Name = "Ryan Hall", Username = "@ryan", Avatar = "https://randomuser.me/api/portraits/men/18.jpg", Bio = "SRE lead", Location = "Salt Lake City, UT" },
        new() { Name = "Sarah Young", Username = "@sarah", Avatar = "https://randomuser.me/api/portraits/women/19.jpg", Bio = "Blockchain developer", Location = "Raleigh, NC" },
        new() { Name = "Tom King", Username = "@tom", Avatar = "https://randomuser.me/api/portraits/men/20.jpg", Bio = "CTO at startup", Location = "Columbus, OH" },
    ];
}

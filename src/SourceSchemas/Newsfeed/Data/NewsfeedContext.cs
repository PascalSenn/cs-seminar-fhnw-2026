using HotChocolate.Execution;

namespace CsSeminar.Newsfeed.Data;

public class NewsfeedContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<PostLike> PostLikes => Set<PostLike>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NewsfeedContext).Assembly);
    }

    public static async Task SeedDataAsync(
        IRequestExecutor executor,
        CancellationToken cancellationToken = default)
    {
        var services = executor.Schema.Services.GetRootServiceProvider();

        await using var scope = services.CreateAsyncScope();
        await using var context =
            scope.ServiceProvider.GetRequiredService<NewsfeedContext>();

        if (await context.Database.EnsureCreatedAsync(cancellationToken))
        {
            var posts = GenerateSeedPosts();
            await context.Posts.AddRangeAsync(posts);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static List<Post> GenerateSeedPosts()
    {
        var now = DateTime.UtcNow;
        var posts = new List<Post>
        {
            new()
            {
                AuthorId = 1, // Alice
                Text = "Just deployed our new microservices architecture! The latency improvements are incredible.",
                CreatedAt = now.AddHours(-1),
                Comments =
                [
                    new() { AuthorId = 2, Text = "Nice work! What framework did you use?", CreatedAt = now.AddMinutes(-50), LikeCount = 3 },
                    new() { AuthorId = 3, Text = "We should do a tech talk about this!", CreatedAt = now.AddMinutes(-30), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 2, CreatedAt = now.AddMinutes(-55) },
                    new() { UserId = 3, CreatedAt = now.AddMinutes(-45) },
                    new() { UserId = 5, CreatedAt = now.AddMinutes(-40) },
                ],
            },
            new()
            {
                AuthorId = 2, // Bob
                Text = "GraphQL vs REST - after 5 years of experience with both, here are my thoughts...",
                ImageUrl = "https://picsum.photos/seed/graphql/800/400",
                ImageCaption = "The evolution of API design",
                CreatedAt = now.AddHours(-3),
                Comments =
                [
                    new() { AuthorId = 1, Text = "Great analysis! I agree with most points.", CreatedAt = now.AddHours(-2), LikeCount = 7 },
                    new() { AuthorId = 4, Text = "Have you tried HotChocolate Fusion?", CreatedAt = now.AddHours(-1).AddMinutes(-30), LikeCount = 2 },
                    new() { AuthorId = 6, Text = "This is the kind of content I come here for", CreatedAt = now.AddMinutes(-45), LikeCount = 4 },
                ],
                Likes =
                [
                    new() { UserId = 1, CreatedAt = now.AddHours(-2).AddMinutes(-30) },
                    new() { UserId = 4, CreatedAt = now.AddHours(-2) },
                    new() { UserId = 6, CreatedAt = now.AddHours(-1) },
                    new() { UserId = 7, CreatedAt = now.AddMinutes(-50) },
                    new() { UserId = 10, CreatedAt = now.AddMinutes(-30) },
                ],
            },
            new()
            {
                AuthorId = 3, // Carol
                Text = "Redesigned the entire onboarding flow today. User testing results look amazing!",
                ImageUrl = "https://picsum.photos/seed/ux-design/800/400",
                ImageCaption = "Before and after comparison",
                CreatedAt = now.AddHours(-5),
                Comments =
                [
                    new() { AuthorId = 7, Text = "The color palette is perfect!", CreatedAt = now.AddHours(-4), LikeCount = 6 },
                    new() { AuthorId = 13, Text = "Can you share the Figma file?", CreatedAt = now.AddHours(-3), LikeCount = 1 },
                ],
                Likes =
                [
                    new() { UserId = 7, CreatedAt = now.AddHours(-4).AddMinutes(-30) },
                    new() { UserId = 13, CreatedAt = now.AddHours(-3) },
                    new() { UserId = 9, CreatedAt = now.AddHours(-2) },
                ],
            },
            new()
            {
                AuthorId = 4, // David
                Text = "Open source tip: always write good commit messages. Your future self will thank you.",
                CreatedAt = now.AddHours(-8),
                Comments =
                [
                    new() { AuthorId = 8, Text = "Conventional commits changed my life", CreatedAt = now.AddHours(-7), LikeCount = 8 },
                ],
                Likes =
                [
                    new() { UserId = 8, CreatedAt = now.AddHours(-7) },
                    new() { UserId = 1, CreatedAt = now.AddHours(-6) },
                ],
            },
            new()
            {
                AuthorId = 5, // Eva
                Text = "Just finished training a model that predicts server failures 30 minutes before they happen. 94% accuracy!",
                CreatedAt = now.AddHours(-10),
                Comments =
                [
                    new() { AuthorId = 12, Text = "What dataset did you use?", CreatedAt = now.AddHours(-9), LikeCount = 3 },
                    new() { AuthorId = 1, Text = "This could save us thousands in downtime costs", CreatedAt = now.AddHours(-8), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 12, CreatedAt = now.AddHours(-9) },
                    new() { UserId = 10, CreatedAt = now.AddHours(-8) },
                    new() { UserId = 18, CreatedAt = now.AddHours(-7) },
                    new() { UserId = 1, CreatedAt = now.AddHours(-6) },
                    new() { UserId = 6, CreatedAt = now.AddHours(-5) },
                    new() { UserId = 14, CreatedAt = now.AddHours(-4) },
                ],
            },
            new()
            {
                AuthorId = 6, // Frank
                Text = "Automated our entire CI/CD pipeline. Deployments went from 45 minutes to 3 minutes.",
                CreatedAt = now.AddHours(-12),
                Comments =
                [
                    new() { AuthorId = 18, Text = "Which CI tool are you using?", CreatedAt = now.AddHours(-11), LikeCount = 2 },
                    new() { AuthorId = 4, Text = "GitHub Actions or Azure DevOps?", CreatedAt = now.AddHours(-10), LikeCount = 1 },
                ],
                Likes =
                [
                    new() { UserId = 18, CreatedAt = now.AddHours(-11) },
                    new() { UserId = 4, CreatedAt = now.AddHours(-10) },
                    new() { UserId = 8, CreatedAt = now.AddHours(-9) },
                ],
            },
            new()
            {
                AuthorId = 7, // Grace
                Text = "Product roadmap for Q2 is finalized! Exciting things coming for our users.",
                CreatedAt = now.AddHours(-15),
                Comments =
                [
                    new() { AuthorId = 14, Text = "Can't wait to start on the new features!", CreatedAt = now.AddHours(-14), LikeCount = 4 },
                ],
                Likes =
                [
                    new() { UserId = 14, CreatedAt = now.AddHours(-14) },
                    new() { UserId = 3, CreatedAt = now.AddHours(-13) },
                ],
            },
            new()
            {
                AuthorId = 8, // Henry
                Text = "Hot take: monoliths are underrated. Not everything needs to be a microservice.",
                CreatedAt = now.AddHours(-18),
                Comments =
                [
                    new() { AuthorId = 1, Text = "Depends on the team size and domain complexity", CreatedAt = now.AddHours(-17), LikeCount = 10 },
                    new() { AuthorId = 2, Text = "Start monolith, extract when needed", CreatedAt = now.AddHours(-16), LikeCount = 8 },
                    new() { AuthorId = 6, Text = "The real question is: can your team manage distributed systems?", CreatedAt = now.AddHours(-15), LikeCount = 6 },
                    new() { AuthorId = 11, Text = "Modular monolith is the sweet spot", CreatedAt = now.AddHours(-14), LikeCount = 12 },
                ],
                Likes =
                [
                    new() { UserId = 1, CreatedAt = now.AddHours(-17) },
                    new() { UserId = 2, CreatedAt = now.AddHours(-16) },
                    new() { UserId = 6, CreatedAt = now.AddHours(-15) },
                    new() { UserId = 11, CreatedAt = now.AddHours(-14) },
                    new() { UserId = 4, CreatedAt = now.AddHours(-13) },
                    new() { UserId = 15, CreatedAt = now.AddHours(-12) },
                    new() { UserId = 20, CreatedAt = now.AddHours(-11) },
                ],
            },
            new()
            {
                AuthorId = 9, // Iris
                Text = "Shipped a new mobile feature using SwiftUI and it feels so much cleaner than UIKit.",
                ImageUrl = "https://picsum.photos/seed/mobile-dev/800/400",
                ImageCaption = "SwiftUI component hierarchy",
                CreatedAt = now.AddHours(-20),
                Comments =
                [
                    new() { AuthorId = 13, Text = "SwiftUI + Combine is chef's kiss", CreatedAt = now.AddHours(-19), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 13, CreatedAt = now.AddHours(-19) },
                    new() { UserId = 3, CreatedAt = now.AddHours(-18) },
                ],
            },
            new()
            {
                AuthorId = 10, // Jack
                Text = "Reminder: update your dependencies. Found 3 critical CVEs in a client's codebase today.",
                CreatedAt = now.AddHours(-22),
                Comments =
                [
                    new() { AuthorId = 6, Text = "Dependabot is your friend", CreatedAt = now.AddHours(-21), LikeCount = 7 },
                    new() { AuthorId = 17, Text = "We run weekly audits now after a close call", CreatedAt = now.AddHours(-20), LikeCount = 3 },
                ],
                Likes =
                [
                    new() { UserId = 6, CreatedAt = now.AddHours(-21) },
                    new() { UserId = 17, CreatedAt = now.AddHours(-20) },
                    new() { UserId = 4, CreatedAt = now.AddHours(-19) },
                    new() { UserId = 8, CreatedAt = now.AddHours(-18) },
                ],
            },
            new()
            {
                AuthorId = 11, // Karen
                Text = "Migrated 200TB of data to the cloud this weekend. Zero downtime. The team crushed it!",
                CreatedAt = now.AddDays(-1),
                Comments =
                [
                    new() { AuthorId = 16, Text = "That's impressive! How did you handle the cutover?", CreatedAt = now.AddDays(-1).AddHours(2), LikeCount = 4 },
                    new() { AuthorId = 18, Text = "Dual-write pattern?", CreatedAt = now.AddDays(-1).AddHours(3), LikeCount = 2 },
                ],
                Likes =
                [
                    new() { UserId = 16, CreatedAt = now.AddDays(-1).AddHours(1) },
                    new() { UserId = 18, CreatedAt = now.AddDays(-1).AddHours(2) },
                    new() { UserId = 6, CreatedAt = now.AddDays(-1).AddHours(3) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-1).AddHours(4) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-1).AddHours(5) },
                ],
            },
            new()
            {
                AuthorId = 12, // Leo
                Text = "Built a GPT-powered code reviewer. It caught a subtle race condition that 3 humans missed.",
                ImageUrl = "https://picsum.photos/seed/ai-code/800/400",
                ImageCaption = "AI-assisted code review in action",
                CreatedAt = now.AddDays(-1).AddHours(-3),
                Comments =
                [
                    new() { AuthorId = 5, Text = "Share the prompt engineering details!", CreatedAt = now.AddDays(-1).AddHours(-2), LikeCount = 6 },
                    new() { AuthorId = 10, Text = "The security implications are interesting", CreatedAt = now.AddDays(-1).AddHours(-1), LikeCount = 3 },
                ],
                Likes =
                [
                    new() { UserId = 5, CreatedAt = now.AddDays(-1).AddHours(-2) },
                    new() { UserId = 10, CreatedAt = now.AddDays(-1).AddHours(-1) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-1) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-1).AddHours(1) },
                ],
            },
            new()
            {
                AuthorId = 13, // Maria
                Text = "CSS Container Queries are a game changer. No more media query hacks for responsive components!",
                CreatedAt = now.AddDays(-1).AddHours(-6),
                Comments =
                [
                    new() { AuthorId = 3, Text = "Finally! Been waiting for this for years", CreatedAt = now.AddDays(-1).AddHours(-5), LikeCount = 8 },
                    new() { AuthorId = 9, Text = "The browser support is solid now too", CreatedAt = now.AddDays(-1).AddHours(-4), LikeCount = 3 },
                ],
                Likes =
                [
                    new() { UserId = 3, CreatedAt = now.AddDays(-1).AddHours(-5) },
                    new() { UserId = 9, CreatedAt = now.AddDays(-1).AddHours(-4) },
                    new() { UserId = 7, CreatedAt = now.AddDays(-1).AddHours(-3) },
                ],
            },
            new()
            {
                AuthorId = 14, // Nathan
                Text = "Year 3 of the startup. We just hit 10k paying customers! The journey has been wild.",
                CreatedAt = now.AddDays(-1).AddHours(-10),
                Comments =
                [
                    new() { AuthorId = 7, Text = "Congratulations! What's been your biggest lesson?", CreatedAt = now.AddDays(-1).AddHours(-9), LikeCount = 5 },
                    new() { AuthorId = 20, Text = "Inspiring! Keep pushing!", CreatedAt = now.AddDays(-1).AddHours(-8), LikeCount = 3 },
                ],
                Likes =
                [
                    new() { UserId = 7, CreatedAt = now.AddDays(-1).AddHours(-9) },
                    new() { UserId = 20, CreatedAt = now.AddDays(-1).AddHours(-8) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-1).AddHours(-7) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-1).AddHours(-6) },
                    new() { UserId = 5, CreatedAt = now.AddDays(-1).AddHours(-5) },
                ],
            },
            new()
            {
                AuthorId = 15, // Olivia
                Text = "Writing docs is a superpower. The best engineers I know are also great technical writers.",
                CreatedAt = now.AddDays(-2),
                Comments =
                [
                    new() { AuthorId = 8, Text = "Documentation-driven development FTW", CreatedAt = now.AddDays(-2).AddHours(1), LikeCount = 9 },
                    new() { AuthorId = 4, Text = "ADRs have been a game changer for our team", CreatedAt = now.AddDays(-2).AddHours(2), LikeCount = 6 },
                ],
                Likes =
                [
                    new() { UserId = 8, CreatedAt = now.AddDays(-2).AddHours(1) },
                    new() { UserId = 4, CreatedAt = now.AddDays(-2).AddHours(2) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-2).AddHours(3) },
                    new() { UserId = 7, CreatedAt = now.AddDays(-2).AddHours(4) },
                ],
            },
            new()
            {
                AuthorId = 16, // Paul
                Text = "PostgreSQL 17 benchmarks are in. The performance improvements for JSONB queries are massive.",
                CreatedAt = now.AddDays(-2).AddHours(-5),
                Comments =
                [
                    new() { AuthorId = 5, Text = "The incremental sort improvements are also great", CreatedAt = now.AddDays(-2).AddHours(-4), LikeCount = 4 },
                ],
                Likes =
                [
                    new() { UserId = 5, CreatedAt = now.AddDays(-2).AddHours(-4) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-2).AddHours(-3) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-2).AddHours(-2) },
                ],
            },
            new()
            {
                AuthorId = 17, // Quinn
                Text = "Automated 80% of our regression tests with Playwright. Manual QA time dropped from 3 days to 4 hours.",
                CreatedAt = now.AddDays(-2).AddHours(-10),
                Comments =
                [
                    new() { AuthorId = 2, Text = "Playwright is incredible. The auto-wait feature alone saves hours.", CreatedAt = now.AddDays(-2).AddHours(-9), LikeCount = 5 },
                    new() { AuthorId = 9, Text = "How do you handle flaky tests?", CreatedAt = now.AddDays(-2).AddHours(-8), LikeCount = 2 },
                ],
                Likes =
                [
                    new() { UserId = 2, CreatedAt = now.AddDays(-2).AddHours(-9) },
                    new() { UserId = 9, CreatedAt = now.AddDays(-2).AddHours(-8) },
                    new() { UserId = 6, CreatedAt = now.AddDays(-2).AddHours(-7) },
                ],
            },
            new()
            {
                AuthorId = 18, // Ryan
                Text = "On-call war story: a single misconfigured cron job brought down production for 2 hours at 3am.",
                CreatedAt = now.AddDays(-3),
                Comments =
                [
                    new() { AuthorId = 6, Text = "Always test your cron expressions in staging first", CreatedAt = now.AddDays(-3).AddHours(1), LikeCount = 11 },
                    new() { AuthorId = 11, Text = "We had the exact same thing happen last month", CreatedAt = now.AddDays(-3).AddHours(2), LikeCount = 4 },
                    new() { AuthorId = 10, Text = "This is why we need better observability", CreatedAt = now.AddDays(-3).AddHours(3), LikeCount = 6 },
                ],
                Likes =
                [
                    new() { UserId = 6, CreatedAt = now.AddDays(-3).AddHours(1) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-3).AddHours(2) },
                    new() { UserId = 10, CreatedAt = now.AddDays(-3).AddHours(3) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-3).AddHours(4) },
                    new() { UserId = 4, CreatedAt = now.AddDays(-3).AddHours(5) },
                    new() { UserId = 17, CreatedAt = now.AddDays(-3).AddHours(6) },
                ],
            },
            new()
            {
                AuthorId = 19, // Sarah
                Text = "Web3 skeptics: smart contracts on L2s are actually practical now. Transaction costs under $0.01.",
                CreatedAt = now.AddDays(-3).AddHours(-5),
                Comments =
                [
                    new() { AuthorId = 14, Text = "What L2 are you building on?", CreatedAt = now.AddDays(-3).AddHours(-4), LikeCount = 2 },
                ],
                Likes =
                [
                    new() { UserId = 14, CreatedAt = now.AddDays(-3).AddHours(-4) },
                    new() { UserId = 12, CreatedAt = now.AddDays(-3).AddHours(-3) },
                ],
            },
            new()
            {
                AuthorId = 20, // Tom
                Text = "Hiring senior engineers is the hardest part of being a CTO. Culture fit matters more than technical skills.",
                CreatedAt = now.AddDays(-3).AddHours(-10),
                Comments =
                [
                    new() { AuthorId = 7, Text = "Strong agree. Toxic 10x developers cost more than they produce.", CreatedAt = now.AddDays(-3).AddHours(-9), LikeCount = 15 },
                    new() { AuthorId = 14, Text = "How do you assess culture fit in interviews?", CreatedAt = now.AddDays(-3).AddHours(-8), LikeCount = 7 },
                    new() { AuthorId = 8, Text = "Pair programming sessions reveal a lot", CreatedAt = now.AddDays(-3).AddHours(-7), LikeCount = 4 },
                ],
                Likes =
                [
                    new() { UserId = 7, CreatedAt = now.AddDays(-3).AddHours(-9) },
                    new() { UserId = 14, CreatedAt = now.AddDays(-3).AddHours(-8) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-3).AddHours(-7) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-3).AddHours(-6) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-3).AddHours(-5) },
                    new() { UserId = 5, CreatedAt = now.AddDays(-3).AddHours(-4) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-3).AddHours(-3) },
                    new() { UserId = 15, CreatedAt = now.AddDays(-3).AddHours(-2) },
                ],
            },
            // Additional posts for volume
            new()
            {
                AuthorId = 1, // Alice again
                Text = "TIL: you can use HTTP/3 in .NET 10 with zero config changes. The performance gains for mobile clients are real.",
                CreatedAt = now.AddDays(-4),
                Comments =
                [
                    new() { AuthorId = 8, Text = "QUIC protocol is the future", CreatedAt = now.AddDays(-4).AddHours(1), LikeCount = 3 },
                ],
                Likes =
                [
                    new() { UserId = 8, CreatedAt = now.AddDays(-4).AddHours(1) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-4).AddHours(2) },
                ],
            },
            new()
            {
                AuthorId = 3, // Carol again
                Text = "Dark mode is not just an aesthetic choice - it reduces eye strain and can save battery on OLED screens.",
                ImageUrl = "https://picsum.photos/seed/dark-mode/800/400",
                ImageCaption = "Dark mode comparison across platforms",
                CreatedAt = now.AddDays(-4).AddHours(-5),
                Likes =
                [
                    new() { UserId = 9, CreatedAt = now.AddDays(-4).AddHours(-4) },
                    new() { UserId = 13, CreatedAt = now.AddDays(-4).AddHours(-3) },
                ],
            },
            new()
            {
                AuthorId = 5, // Eva again
                Text = "Data quality > model complexity. Every. Single. Time.",
                CreatedAt = now.AddDays(-5),
                Comments =
                [
                    new() { AuthorId = 12, Text = "GIGO - Garbage In, Garbage Out", CreatedAt = now.AddDays(-5).AddHours(1), LikeCount = 8 },
                    new() { AuthorId = 16, Text = "Data engineers are the unsung heroes", CreatedAt = now.AddDays(-5).AddHours(2), LikeCount = 6 },
                ],
                Likes =
                [
                    new() { UserId = 12, CreatedAt = now.AddDays(-5).AddHours(1) },
                    new() { UserId = 16, CreatedAt = now.AddDays(-5).AddHours(2) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-5).AddHours(3) },
                ],
            },
            new()
            {
                AuthorId = 8, // Henry again
                Text = "Spent the weekend refactoring our event sourcing implementation. Sometimes you need to slow down to speed up.",
                CreatedAt = now.AddDays(-5).AddHours(-8),
                Comments =
                [
                    new() { AuthorId = 4, Text = "Event sourcing is tricky to get right", CreatedAt = now.AddDays(-5).AddHours(-7), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 4, CreatedAt = now.AddDays(-5).AddHours(-7) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-5).AddHours(-6) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-5).AddHours(-5) },
                ],
            },
            new()
            {
                AuthorId = 10, // Jack again
                Text = "PSA: rotate your API keys regularly. Just found a key from 2019 still active in our system.",
                CreatedAt = now.AddDays(-6),
                Comments =
                [
                    new() { AuthorId = 18, Text = "Vault + auto-rotation solves this", CreatedAt = now.AddDays(-6).AddHours(1), LikeCount = 4 },
                ],
                Likes =
                [
                    new() { UserId = 18, CreatedAt = now.AddDays(-6).AddHours(1) },
                    new() { UserId = 6, CreatedAt = now.AddDays(-6).AddHours(2) },
                ],
            },
            new()
            {
                AuthorId = 14, // Nathan again
                Text = "Biggest startup lesson: talk to users every single week. Not monthly. Not quarterly. Weekly.",
                CreatedAt = now.AddDays(-6).AddHours(-5),
                Likes =
                [
                    new() { UserId = 7, CreatedAt = now.AddDays(-6).AddHours(-4) },
                    new() { UserId = 20, CreatedAt = now.AddDays(-6).AddHours(-3) },
                    new() { UserId = 3, CreatedAt = now.AddDays(-6).AddHours(-2) },
                    new() { UserId = 15, CreatedAt = now.AddDays(-6).AddHours(-1) },
                ],
            },
            new()
            {
                AuthorId = 2, // Bob again
                Text = "Code review tip: review for intent, not just correctness. Understanding WHY a change was made matters more than HOW.",
                CreatedAt = now.AddDays(-7),
                Comments =
                [
                    new() { AuthorId = 15, Text = "This is why good PR descriptions matter", CreatedAt = now.AddDays(-7).AddHours(1), LikeCount = 10 },
                    new() { AuthorId = 4, Text = "Context in commit messages saves everyone time", CreatedAt = now.AddDays(-7).AddHours(2), LikeCount = 7 },
                ],
                Likes =
                [
                    new() { UserId = 15, CreatedAt = now.AddDays(-7).AddHours(1) },
                    new() { UserId = 4, CreatedAt = now.AddDays(-7).AddHours(2) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-7).AddHours(3) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-7).AddHours(4) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-7).AddHours(5) },
                    new() { UserId = 20, CreatedAt = now.AddDays(-7).AddHours(6) },
                ],
            },
            new()
            {
                AuthorId = 6, // Frank again
                Text = "Infrastructure as Code is non-negotiable in 2026. If it's not in git, it doesn't exist.",
                CreatedAt = now.AddDays(-7).AddHours(-8),
                Comments =
                [
                    new() { AuthorId = 11, Text = "Pulumi or Terraform?", CreatedAt = now.AddDays(-7).AddHours(-7), LikeCount = 3 },
                    new() { AuthorId = 18, Text = "Bicep for Azure, Terraform for multi-cloud", CreatedAt = now.AddDays(-7).AddHours(-6), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 11, CreatedAt = now.AddDays(-7).AddHours(-7) },
                    new() { UserId = 18, CreatedAt = now.AddDays(-7).AddHours(-6) },
                    new() { UserId = 4, CreatedAt = now.AddDays(-7).AddHours(-5) },
                ],
            },
            new()
            {
                AuthorId = 12, // Leo again
                Text = "The best AI tools don't replace developers - they amplify them. Think power tools, not robots.",
                CreatedAt = now.AddDays(-8),
                Comments =
                [
                    new() { AuthorId = 5, Text = "Couldn't agree more. Context is everything.", CreatedAt = now.AddDays(-8).AddHours(1), LikeCount = 9 },
                    new() { AuthorId = 1, Text = "The productivity boost is real once you learn to prompt well", CreatedAt = now.AddDays(-8).AddHours(2), LikeCount = 6 },
                ],
                Likes =
                [
                    new() { UserId = 5, CreatedAt = now.AddDays(-8).AddHours(1) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-8).AddHours(2) },
                    new() { UserId = 7, CreatedAt = now.AddDays(-8).AddHours(3) },
                    new() { UserId = 14, CreatedAt = now.AddDays(-8).AddHours(4) },
                    new() { UserId = 20, CreatedAt = now.AddDays(-8).AddHours(5) },
                ],
            },
            new()
            {
                AuthorId = 20, // Tom again
                Text = "3 things I wish I knew before becoming CTO: 1) It's 80% people, 20% tech. 2) Say no more often. 3) Delegate or die.",
                CreatedAt = now.AddDays(-8).AddHours(-6),
                Comments =
                [
                    new() { AuthorId = 7, Text = "Point 1 is so underrated", CreatedAt = now.AddDays(-8).AddHours(-5), LikeCount = 12 },
                    new() { AuthorId = 14, Text = "Learning to say no was the hardest but most impactful skill", CreatedAt = now.AddDays(-8).AddHours(-4), LikeCount = 8 },
                    new() { AuthorId = 8, Text = "Delegate or die - stealing this for my team retro", CreatedAt = now.AddDays(-8).AddHours(-3), LikeCount = 5 },
                ],
                Likes =
                [
                    new() { UserId = 7, CreatedAt = now.AddDays(-8).AddHours(-5) },
                    new() { UserId = 14, CreatedAt = now.AddDays(-8).AddHours(-4) },
                    new() { UserId = 8, CreatedAt = now.AddDays(-8).AddHours(-3) },
                    new() { UserId = 1, CreatedAt = now.AddDays(-8).AddHours(-2) },
                    new() { UserId = 2, CreatedAt = now.AddDays(-8).AddHours(-1) },
                    new() { UserId = 5, CreatedAt = now.AddDays(-8) },
                    new() { UserId = 11, CreatedAt = now.AddDays(-7).AddHours(-11) },
                    new() { UserId = 15, CreatedAt = now.AddDays(-7).AddHours(-10) },
                    new() { UserId = 19, CreatedAt = now.AddDays(-7).AddHours(-9) },
                ],
            },
        };

        return posts;
    }
}

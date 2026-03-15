var builder = DistributedApplication.CreateBuilder(args);

// Enable GraphQL schema orchestration
builder.AddGraphQLOrchestrator();

// Shared PostgreSQL instance with separate databases per service
var postgres = builder.AddPostgres("postgres");

// --- Subgraph: Users Service ---
var usersApi = builder
    .AddProject<Projects.CsSeminar_Users>("users-api")
    .WithReference(postgres.AddDatabase("users-db"))
    .WithGraphQLSchemaEndpoint()
    .WaitFor(postgres);

// --- Subgraph: Newsfeed Service ---
var newsfeedApi = builder
    .AddProject<Projects.CsSeminar_Newsfeed>("newsfeed-api")
    .WithReference(postgres.AddDatabase("newsfeed-db"))
    .WithGraphQLSchemaEndpoint()
    .WaitFor(postgres);

// --- Gateway: Fusion + YARP ---
var gateway = builder
    .AddProject<Projects.CsSeminar_Gateway>("gateway-api")
    .WithGraphQLSchemaComposition(
        settings: new GraphQLCompositionSettings
        {
            EnableGlobalObjectIdentification = true,
            EnvironmentName = "aspire"
        })
    .WithReference(usersApi)
    .WithReference(newsfeedApi);

// --- Frontend: REST client (Vite dev server on port 3001) ---
builder.AddViteApp("frontend-rest", "../../frontend-rest")
    .WithReference(gateway);

// --- Frontend: GraphQL + Relay client (Vite dev server on port 3002) ---
builder.AddViteApp("frontend-graphql", "../../frontend-graphql")
    .WithReference(gateway);

builder.Build().Run();

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(Env.GatewayApi, Env.Version);

builder.Services.AddCors();

builder.Services
    .AddHeaderPropagation(c =>
    {
        c.Headers.Add("GraphQL-Preflight");
    });

builder.Services
    .AddHttpClient("fusion")
    .AddHeaderPropagation();

// GraphQL Gateway via HotChocolate Fusion
builder
    .AddGraphQLGateway()
    .AddFileSystemConfiguration("./gateway.far")
    .ModifyRequestOptions(o => o.CollectOperationPlanTelemetry = true);

// YARP Reverse Proxy for REST routing
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.UseHeaderPropagation();

// GraphQL endpoint
app.MapGraphQL();

// YARP reverse proxy for REST endpoints
app.MapReverseProxy();

app.MapDefaultEndpoints();

app.Run();

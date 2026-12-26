using CapCanvo.API.Hubs;
using CapCanvo.Core.Interfaces;
using CapCanvo.Infrastructure.Config;
using CapCanvo.Infrastructure.Persistence;
using CapCanvo.Infrastructure.Repositories;
using CapCanvo.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json.Serialization;

// MUST be the first thing that runs � clears the legacy claim-renaming behavior
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

var builder = WebApplication.CreateBuilder(args);

// --- Add services to the container.
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IBoardRepository, BoardRepository>();
builder.Services.AddScoped<IBoardMemberRepository, BoardMemberRepository>();
builder.Services.AddScoped<IBoardService, BoardService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://capcanvo-chi.vercel.app",
                "https://capcanvo.anirbanmanna.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var clerkSettings = builder.Configuration.GetSection("ClerkSettings").Get<ClerkSettings>()!;
builder.Services.Configure<ClerkSettings>(builder.Configuration.GetSection("ClerkSettings"));

// -- Redis
var redisConnectionString = builder.Configuration.GetSection("RedisSettings").Get<RedisSettings>()
    ?? throw new InvalidOperationException("Redis connection string is not configured.");
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString.ConnectionString));
builder.Services.AddScoped<IPresenceService, RedisPresenceService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = clerkSettings.AuthorityUrl;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            NameClaimType = "sub"
        };
        options.MapInboundClaims = false;

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs", StringComparison.OrdinalIgnoreCase))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddSignalR().AddJsonProtocol(options => 
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter())
);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<CanvasHub>("/hubs/canvas");
app.MapGet("/health", () => Results.Ok("Healthy"));
app.MapGet("/redis-check", async (IConnectionMultiplexer redis) =>
{
    var db = redis.GetDatabase();
    await db.StringSetAsync("test-key", "hello from capcanvo");
    var value = await db.StringGetAsync("test-key");
    return Results.Ok(new { value = value.ToString() });
});

app.Run();
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using OpenGarden.Server.Constants;
using OpenGarden.Server.Data;
using OpenGarden.Server.Endpoints;
using OpenGarden.Server.Jobs;
using OpenGarden.Server.Services;
using FluentValidation;
using System.Diagnostics;
using OpenGarden.Server.Hubs;
using NodaTime;
using System.Text.Json.Serialization;

// Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
            "/var/log/opengarden.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    Log.Information("Starting web application");
    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddJsonFile("game.json", optional: true, reloadOnChange: false);
    GameConstants.Load(builder.Configuration);

    builder.Services.AddSerilog();

    builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
                policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()));

    builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = builder.Configuration.GetValue("RateLimiting:PermitLimit", 100),
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            options.AddPolicy("GuestCreation", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = builder.Configuration.GetValue("RateLimiting:GuestCreationPermitLimit", 2),
                            Window = TimeSpan.FromMinutes(5),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        }));
        });

    builder.Services.AddDbContextPool<AppDbContext>(opt =>
            opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"),
                o => o
                .UseNodaTime()));
    // o.MapEnum<Mood>("mood") later for using postgres enums.

    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 8;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
        .AddEntityFrameworkStores<AppDbContext>();

    builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
    .AddJwtBearer(options =>
            {
                options.TokenValidationParameters.ValidIssuer = builder.Configuration["Jwt:Issuer"];
                options.TokenValidationParameters.ValidAudience = builder.Configuration["Jwt:Audience"];
                options.TokenValidationParameters.IssuerSigningKey =
                    new SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!));

                options.Events.OnMessageReceived = context =>
                {
                    var token = context.Request.Cookies["accessToken"];
                    if (!string.IsNullOrEmpty(token))
                    {
                        context.Token = token;
                    }
                    return Task.CompletedTask;
                };
            });

    builder.Services.AddAuthorization();
    builder.Services.AddOpenApi();
    builder.Services.AddScoped<TokenProvider>();
    builder.Services.AddHostedService<ExpiredTokenCleanupJob>();

    if (builder.Configuration.GetValue("Spawner:Enabled", true))
        builder.Services.AddHostedService<PlantSpawnerJob>();

    builder.Services.AddSignalR()
        .AddJsonProtocol(options =>
                options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddValidatorsFromAssemblyContaining<Program>();
    builder.Services.AddSingleton<IClock>(SystemClock.Instance);
    builder.Services.AddSingleton<ClientUpdater>();
    builder.Services.AddScoped<PlantingService>();
    builder.Services.AddScoped<EnergyService>();
    builder.Services.AddScoped<HarvestService>();
    builder.Services.AddScoped<PlayerStateService>();

    var app = builder.Build();

    app.Use(async (ctx, next) =>
    {
        var start = Stopwatch.GetTimestamp();
        await next();
        var elapsed = Stopwatch.GetElapsedTime(start);

        Console.WriteLine($"Request took {elapsed}");
    });

    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseRateLimiter();
    app.MapOpenApi();
    app.MapScalarApiReference("/docs", options =>
            options
            .WithTitle("OpenGarden API")
            .WithTheme(ScalarTheme.Saturn)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.Fetch)
            );

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roleManager.RoleExistsAsync(Roles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Admin));
        }
        if (!await roleManager.RoleExistsAsync(Roles.Member))
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Member));
        }
        if (!await roleManager.RoleExistsAsync(Roles.Guest))
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Guest));
        }
    }

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapEndpoints();
    app.MapHub<GameHub>("/hubs/game");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }

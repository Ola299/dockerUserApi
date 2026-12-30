
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using UserTaskApi.Data;
using UserTaskApi.Mappings;
using UserTaskApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// ENVIRONMENT DIAGNOSTICS
// --------------------------------------------------

Console.WriteLine("CONTENT ROOT: " + builder.Environment.ContentRootPath);
Console.WriteLine("ENVIRONMENT: " + builder.Environment.EnvironmentName);

// --------------------------------------------------
// SERILOG
// --------------------------------------------------

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// --------------------------------------------------
// DATABASE
// --------------------------------------------------

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Brak ConnectionStrings:DefaultConnection w appsettings.json");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// --------------------------------------------------
// PASSWORD HASHER
// --------------------------------------------------

builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// --------------------------------------------------
// AUTOMAPPER 17
// --------------------------------------------------
builder.Services.AddAutoMapper(cfg => { }, typeof(UserProfile));
// --------------------------------------------------
// CONTROLLERS
// --------------------------------------------------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --------------------------------------------------
// SWAGGER
// --------------------------------------------------

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "UserTaskApi",
        Version = "v1",
        Description = "API do zarządzania użytkownikami i zadaniami"
    });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Description = "Wpisz: Bearer {twój_jwt}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// --------------------------------------------------
// JWT AUTHENTICATION
// --------------------------------------------------

var jwtConfig = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtConfig["Key"]
    ?? throw new InvalidOperationException(
        "Brak konfiguracji Jwt:Key w appsettings.json");

var issuer = jwtConfig["Issuer"]
    ?? throw new InvalidOperationException(
        "Brak konfiguracji Jwt:Issuer");

var audience = jwtConfig["Audience"]
    ?? throw new InvalidOperationException(
        "Brak konfiguracji Jwt:Audience");

var key = Encoding.UTF8.GetBytes(jwtKey);

if (key.Length < 32)
{
    throw new InvalidOperationException(
        "Klucz JWT musi mieć minimum 32 bajty.");
}

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = issuer,
                ValidAudience = audience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(key),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

// --------------------------------------------------
// BUILD APPLICATION
// --------------------------------------------------

var app = builder.Build();

// Przy uruchomieniu w Docker Compose baza jest gotowa przed startem API.
// Zastosuj migracje, aby nowa instancja SQL Servera miała wymagany schemat.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

// --------------------------------------------------
// STARTUP DIAGNOSTICS
// --------------------------------------------------

app.Lifetime.ApplicationStarted.Register(() =>
{
    Log.Information("==================================");
    Log.Information("UserTaskApi APPLICATION STARTED");

    foreach (var address in app.Urls)
    {
        Log.Information("Listening on: {Address}", address);
    }

    Log.Information("==================================");
});

// --------------------------------------------------
// ERROR HANDLING
// --------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

app.UseSerilogRequestLogging();

// --------------------------------------------------
// STATIC FILES
// --------------------------------------------------

app.UseDefaultFiles();
app.UseStaticFiles();

// --------------------------------------------------
// SWAGGER
// --------------------------------------------------

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "UserTaskApi v1");

    options.RoutePrefix = "swagger";
});

// --------------------------------------------------
// HTTPS
// --------------------------------------------------

app.UseHttpsRedirection();

// --------------------------------------------------
// AUTHENTICATION & AUTHORIZATION
// --------------------------------------------------

app.UseAuthentication();
app.UseAuthorization();

// --------------------------------------------------
// HEALTH CHECK
// --------------------------------------------------

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "UserTaskApi",
        Timestamp = DateTime.UtcNow
    });
});

// --------------------------------------------------
// ERROR ENDPOINT
// --------------------------------------------------

app.MapGet("/error", () =>
{
    return Results.Problem(
        title: "Wystąpił błąd serwera",
        statusCode: 500);
});

// --------------------------------------------------
// API CONTROLLERS
// --------------------------------------------------

app.MapControllers();

// --------------------------------------------------
// ROOT ENDPOINT
// --------------------------------------------------
//OLAM
//app.MapGet("/", () =>
//    Results.Redirect("/swagger"));

app.MapGet("/", () =>
{
    return Results.Redirect("/index.html");
});
// --------------------------------------------------
// RUN APPLICATION
// --------------------------------------------------

try
{
    Log.Information("Starting UserTaskApi...");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "UserTaskApi terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

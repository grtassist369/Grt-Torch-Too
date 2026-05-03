using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/grt-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger/OpenAPI Configuration with JWT Bearer
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GRT Torch Bearer API",
        Version = "v1.0",
        Description = "Secure Professional Identity Infrastructure Platform",
        Contact = new OpenApiContact
        {
            Name = "GRT Assist",
            Email = "support@grtassist.com"
        }
    });

    // Add JWT Bearer security scheme to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] { }
        }
    });
});

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    
builder.Services.AddDbContext<GrtDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        )
    ));

// CORS Configuration - Hardened for security
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalDevelopment", policy =>
    {
        // Development: Allow specific origins
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:8081",
            "http://localhost:5173",
            "http://127.0.0.1:3000"
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });

    // Alternative: Production policy (restrict more)
    options.AddPolicy("AllowProduction", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();
            
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Authentication - JWT Bearer
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secret = jwtSettings.GetValue<string>("Secret") 
    ?? throw new InvalidOperationException("JWT Secret not configured");
var issuer = jwtSettings.GetValue<string>("Issuer") ?? "GrtTorchBearer";
var audience = jwtSettings.GetValue<string>("Audience") ?? "GrtTorchBearerAPI";

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Application Services Registration
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<ITrustEngineService, TrustEngineService>();
builder.Services.AddScoped<IVaultService, VaultService>();
builder.Services.AddScoped<ISecureEmailService, SecureEmailService>();
builder.Services.AddScoped<IRiskDetectionService, RiskDetectionService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IMarketService, MarketService>();
builder.Services.AddScoped<IBusinessService, BusinessService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IAiService, AiService>();

builder.Services.AddHttpContextAccessor();

// Health Checks
builder.Services.AddHealthChecks();

// Build the app
var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GRT Torch Bearer API v1");
        c.OAuthUsePkce();
    });

    // Enable detailed error pages in development
    app.UseDeveloperExceptionPage();
}
else
{
    // Production: Use error handler
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

// Health check endpoint
app.MapHealthChecks("/health");

// Security Middleware
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});

// CORS Middleware (before auth)
var corsPolicy = app.Environment.IsDevelopment() 
    ? "AllowLocalDevelopment"
    : "AllowProduction";
app.UseCors(corsPolicy);

// Request validation and security pipeline
app.UseMiddleware<GrtTorchBearer.API.Middleware.ValidationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GrtTorchBearer.API.Middleware.JourneyTrackingMiddleware>();
app.UseMiddleware<GrtTorchBearer.API.Middleware.AuditLoggingMiddleware>();

// Routing
app.MapControllers();

// Seed database and run migrations
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<GrtDbContext>();
        
        // Ensure database exists
        Log.Information("Ensuring database exists...");
        await dbContext.Database.EnsureCreatedAsync();
        
        // Apply pending migrations
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            Log.Information("Applying database migrations...");
            await dbContext.Database.MigrateAsync();
        }
        
        // Optional: Seed initial data
        await SeedDatabaseAsync(dbContext);
        Log.Information("Database ready");
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "An error occurred during migration");
        throw;
    }
}

app.Run();

// Database seeding helper
static async Task SeedDatabaseAsync(GrtDbContext dbContext)
{
    // Add initial seed data here if needed
    await Task.CompletedTask;
}
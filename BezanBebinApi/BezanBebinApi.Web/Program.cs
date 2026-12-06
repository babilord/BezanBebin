using System.Text;
using DotNet.RateLimiter;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using BezanBebinApi.Web.Data;
using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Model.SqlModels;
using BezanBebinApi.IocLayer;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Hosting;
using System.Reflection;
using Swashbuckle.AspNetCore.Swagger;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

Directory.CreateDirectory("logs"); // ایجاد مسیر اگر وجود ندارد

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .MinimumLevel.Debug()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Debug)
        .Enrich.FromLogContext()
        .WriteTo.File(
            Path.Combine("logs", "diagnostics-.txt"),
            rollingInterval: RollingInterval.Hour,
            shared: true,
            flushToDiskInterval: TimeSpan.FromSeconds(1),
            fileSizeLimitBytes: 524288000,
            restrictedToMinimumLevel: LogEventLevel.Debug
        )
        .WriteTo.Console();
});

// Register DiagnosticContext
builder.Services.AddSingleton<DiagnosticContext>();

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
})
    .AddRoles<IdentityRole>()
    .AddRoleManager<RoleManager<IdentityRole>>()
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages();
builder.Services.AddMapping();
builder.Services.AddLogging();
builder.Services.AddSingletonService(config);
builder.Services.AppSettingConfig(config);
builder.Services.AddRepositoryInstance();
builder.Services.AddServicesDependency();
builder.Services.AddHostedService();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BezanBebinApi.Web", Version = "v1" });


    // Enable annotations for the Swagger UI
    c.EnableAnnotations();

    // Add a security definition for JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // Add a security requirement for the entire API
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
            new List<string>()
        }
    });

});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyOrigin",
        builder => builder.WithOrigins(
                "http://bzanbbin.ir",
                "https://bzanbbin.ir",
                "http://localhost:7278",
                "https://localhost:7278",
                "http://127.0.0.1:7000",
                "https://127.0.0.1:7001",
                "http://127.0.0.1",
                "https://127.0.0.1",
                "http://localhost",
                "https://localhost")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});
builder.Services.AddRateLimitService(config);

// Add authentication services
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]))
    };
}).AddCookie(options =>
{
    options.SlidingExpiration = true;
    options.Events.OnSigningIn = context =>
    {
        // Check for a specific claim in the user identity
        var rememberMeClaim = context.Principal?.Claims.FirstOrDefault(c => c.Type == "RememberMe");
        if (rememberMeClaim is null || rememberMeClaim.Value != "true") return Task.CompletedTask;
        // Set the cookie to expire in 7 days for "Remember Me"
        var timeSpan = TimeSpan.FromDays(7);
        context.Properties.ExpiresUtc = DateTime.UtcNow.Add(timeSpan);

        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin", "Customer service", "Damage Waiver", "Bank transfers"));
    options.AddPolicy("UserPolicy", policy => policy.RequireRole("User", "Renter", "Owner"));
    options.AddPolicy("EveryOnePolicy", policy => policy.RequireRole("User", "Renter", "Owner", "Admin", "Customer service", "Damage Waiver", "Bank transfers"));
});
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, CustomAuthorizationMiddlewareResultHandler>();
builder.Services.AddSignalR(options =>
{
    options.KeepAliveInterval = TimeSpan.FromSeconds(10); // Ping clients every 10s
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30); // Mark disconnected after 30s of no response
});
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseSwagger(new Swashbuckle.AspNetCore.Swagger.SwaggerOptions());
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "BezanBebinApi.Web v1");
        c.InjectJavascript("/swagger-custom.js");
    });
}

app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapHub<PresenceHub>("/presenceHub");
app.MapRazorPages();
app.IntializeDatabase();
app.UseCors("AllowAnyOrigin");
app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
app.Run();
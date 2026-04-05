using LanManager.ApiService.Configuration;
using LanManager.ApiService.Hubs;
using LanManager.ApiService.Services;
using LanManager.Data;
using LanManager.Data.Models.Identity;
using LanManager.Data.Roles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//Add SignalR
builder.Services.AddSignalR();

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        ["application/octet-stream"]);
});


//Add sql
var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.AddSqlServerDbContext<LanManagerContext>("sql", config =>
{
    config.ConnectionString = connectionString;
});


builder.Services.AddTransient<IJwtService, JwtService>();

//Add Identity
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LanManagerContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager<SignInManager<ApplicationUser>>();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // User
    options.User.RequireUniqueEmail = false;
});

JwtSettings jwtSettings = new();
builder.Configuration.GetSection(JwtSettings.SectionName)
    .Bind(jwtSettings);
builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .ValidateDataAnnotations();

builder.Services.AddAuthentication()
    .AddCookie("Identity.Application");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.Audience = jwtSettings.Audience;
        options.Authority = jwtSettings.Authority;

        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key ?? "")),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();


// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Add services to the container
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (app.Environment.IsDevelopment())
{
    //app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseResponseCompression();

app.MapHub<AttendeeGuardHub>("/attendee-guard");
app.MapControllers();
app.MapDefaultEndpoints();

// Add roles to the database if missing
DbContextOptionsBuilder<LanManagerContext> optionsBuilder = new();
optionsBuilder.UseSqlServer(app.Configuration.GetConnectionString("DbConnection"));
using LanManagerContext dbContext = new(optionsBuilder.Options);

IdentityRole[] roles = [.. dbContext.Roles];
string[] allRoles = Roles.AllRoles;
if (!allRoles.Any(x => roles.Any(y => y.Name == x)))
{
    IdentityRole[] newRoles = [.. allRoles.Where(x => !roles.Any(y => y.Name == x)).Select(x => new IdentityRole()
    {
        Name = x,
        NormalizedName = x.ToUpper()
    })];
    dbContext.Roles.AddRange(newRoles);
    dbContext.SaveChanges();
}

app.Run();
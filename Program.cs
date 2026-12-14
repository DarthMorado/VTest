using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VTest.Db;
using VTest.Db.Repositories;
using VTest.Db.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// Connection settings come from environment variables. Only the test database is used for now.
builder.Services.AddDbContext<Database>(options => options.UseSqlServer(new SqlConnectionStringBuilder
{
    DataSource = builder.Configuration["CLAUDE_DATABASE_SERVER_NAME"],
    UserID = builder.Configuration["CLAUDE_DATABASE_LOGIN"],
    Password = builder.Configuration["CLAUDE_DATABASE_PASSWORD"],
    InitialCatalog = builder.Configuration["CLAUDE_DATABASE_TEST_DB"],
    // The test server's certificate is self-signed. Do not carry this over to production.
    TrustServerCertificate = true,
}.ConnectionString));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();

var auth = builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Auth/Login");

// Set with user-secrets or environment variables, never in a committed file.
var google = builder.Configuration.GetSection("Authentication:Google");
if (!string.IsNullOrEmpty(google["ClientId"]) && !string.IsNullOrEmpty(google["ClientSecret"]))
{
    auth.AddGoogle(options =>
    {
        options.ClientId = google["ClientId"]!;
        options.ClientSecret = google["ClientSecret"]!;
        // The defaults (SameSite=None, always Secure) can be rejected on http://localhost.
        options.CorrelationCookie.SameSite = SameSiteMode.Lax;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        // Cancelling on Google's page returns to the site instead of an error page.
        options.AccessDeniedPath = "/";
    });
}

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultControllerRoute();
app.Run();

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TricityCab.Data;
using TricityCab.Models;
using TricityCab.Security;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Database connection
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Send sign-in redirects to the TricityCab pages
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

// Identity UI pages
builder.Services.AddRazorPages();

var app = builder.Build();
// Create roles and initial owner account
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);
}
// HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Old default login/register links go to our own pages
app.MapGet("/Identity/Account/Login", (HttpContext c) =>
    Results.Redirect("/Account/Login" + c.Request.QueryString)).WithOrder(-1);
app.MapGet("/Identity/Account/Register", () =>
    Results.Redirect("/Account/Register")).WithOrder(-1);

// Identity routes
app.MapRazorPages();

app.Run();
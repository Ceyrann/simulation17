using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Simulation17.Areas.AdminPanel.ViewModel;
using Simulation17.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<AppUser, IdentityRole>(options=>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(15);

}).AddDefaultTokenProviders().AddEntityFrameworkStores<LandingDbContext>();
builder.Services.AddDbContext<LandingDbContext>(options=>
    {
        options.UseSqlServer("Server=.\\SQLEXPRESS;Database=SoftLandingDb;Trusted_Connection=True;TrustServerCertificate=True");
    });
var app = builder.Build();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
   

app.Run();

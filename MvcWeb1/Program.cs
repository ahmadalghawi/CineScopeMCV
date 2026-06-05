using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Services;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MvcWeb1Context") ?? throw new InvalidOperationException("Connection string 'MvcWeb1Context' not found.");

builder.Services.AddDbContext<MvcWeb1Context>(options => options.UseSqlServer(connectionString));

// ASP.NET Identity with role support (custom MVC login/register pages).
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireNonAlphanumeric = false; // simpler passwords while learning
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<MvcWeb1Context>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// TMDB external movie API client.
builder.Services.AddHttpClient<TmdbService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed sample movies, roles, and the admin/member users on startup.
using (var scope = app.Services.CreateScope())
{
    MvcWeb1.SeedData.Initialize(scope.ServiceProvider);
    await MvcWeb1.SeedData.InitializeIdentityAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

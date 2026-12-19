
using CineMatch.Models;
using CineMatch.Services;
using CineMatch.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// Authentication and Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Movie Search and TMDB
builder.Services.AddHttpClient<TMDBService>();
builder.Services.AddTransient<MovieSearch>();

// Anabiya's Recommendation Services
builder.Services.AddScoped<RecommendationService>();

// Areeha's Recommendation Sorting Services
builder.Services.AddSingleton<MovieStack>();
builder.Services.AddSingleton<MovieSorting>();

// Anoosha's Watch Later and Genre Preference
builder.Services.AddSingleton<WatchLaterLinkedList>();
builder.Services.AddSingleton<GenrePreference>();

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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


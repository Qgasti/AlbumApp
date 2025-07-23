using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using AlbumApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

/*var connectionString =
    $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=" +
    $"{builder.Environment.ContentRootPath}\\App_Data\\AlbumDb.mdf;" +
    $"Integrated Security=True;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<AlbumDbContext>(options =>
    options.UseSqlServer(connectionString));*/
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);
builder.Services.AddDbContext<AlbumDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Home/Gallery";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue;
});
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = long.MaxValue;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();
//app.UseCookiePolicy();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "photo",
    pattern: "Gallery/Album/{albumId:int}/{photoId:int}",
    defaults: new { controller = "Home", action = "Photo" }
);

app.MapControllerRoute(
    name: "album",
    pattern: "Gallery/Album/{id:int}",
    defaults: new { controller = "Home", action = "Album" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Gallery}/{id?}");

app.Run();
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PsychoTest.Data;

var b = WebApplication.CreateBuilder(args);
b.Services.AddRazorPages(o => o.Conventions.AuthorizeFolder("/Admin", "AdminOnly"));
b.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/Login"; o.ExpireTimeSpan = TimeSpan.FromHours(8); o.Cookie.HttpOnly = true; });
b.Services.AddAuthorization(o => o.AddPolicy("AdminOnly", p => p.RequireRole("Admin")));
b.Services.AddDbContext<AppDb>(o => o.UseSqlServer(b.Configuration.GetConnectionString("Default")));
var app = b.Build();

using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.EnsureCreated();
    Seed.Run(db, app.Configuration);
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
Api.Map(app);
app.Run();

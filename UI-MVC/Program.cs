using AspNetCoreLiveMonitoring.Extensions;
using Microsoft.EntityFrameworkCore;
using SpaceSystem.BL;
using SpaceSystem.DAL;
using SpaceSystem.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PlanetDbContext>(optionsBuilder => 
    optionsBuilder.UseSqlite("Data Source=../space.db"));
builder.Services.AddScoped<IRepository, EFRepository>();
builder.Services.AddScoped<IManager, Manager>();

builder.Services.AddLiveMonitoring();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{ 
    bool resetDatabse = true;
    
    var planetDbContext = scope.ServiceProvider.GetRequiredService<PlanetDbContext>();
    bool created = planetDbContext.CreateDatabase(resetDatabse);

    if (created && resetDatabse)
    {
        DataSeeder.Seed(planetDbContext);
    }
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

app.UseAndMapLiveMonitoring();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
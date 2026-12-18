using api.data;
using Microsoft.EntityFrameworkCore;
using steam_library_tracker_brandon_langehennig2.Repos;
using steam_library_tracker_brandon_langehennig2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IGamesRepository, GamesRepository>();
builder.Services.AddScoped<IGamesServices, GamesServices>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("https://localhost:3000, https://steam-library-tracker-frontend-bran.vercel.app/steamlibrary")
        //this allows our content-type
        .AllowAnyHeader()
        //this allows our GET, POST, PUT etc.
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

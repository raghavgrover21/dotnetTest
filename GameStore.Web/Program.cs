


using GameStore.Application.Services;
using GameStore.Domain;
using GameStore.Infrastructure.Repositories;
using GameStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAntiforgery();

// Connection strings from configuration
var readConnectionString = builder.Configuration.GetConnectionString("ReadConnection")
    ?? throw new InvalidOperationException("Connection string 'ReadConnection' not found.");
var writeConnectionString = builder.Configuration.GetConnectionString("WriteConnection")
    ?? throw new InvalidOperationException("Connection string 'WriteConnection' not found.");

//Dependency Injection - Use Write connection (includes both read and write)
builder.Services.AddDbContext<GameStoreDbContext>(opts => opts.UseNpgsql(writeConnectionString));
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<CsvParserService>();
builder.Services.AddScoped<GameService>();


var app = builder.Build();
app.UseAntiforgery();

// Migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameStoreDbContext>();
    db.Database.Migrate();
}



app.MapGet("/", async (GameService svc) => await svc.GetAllGamesAsync());
app.MapGet("/games/{id}", async (int id, GameService svc) => await svc.GetGameByIdAsync(id));
app.MapGet("/todo", () => "Your todo list is empty!");

app.MapPost("/games/bulk-upload", async (IFormFile file, GameService svc) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("File is required");

    using var stream = file.OpenReadStream();
    var uploadedCount = await svc.BulkUploadGamesAsync(stream);
    
    return Results.Ok(new { message = $"Successfully uploaded {uploadedCount} games", count = uploadedCount });
}).DisableAntiforgery();

app.Run();

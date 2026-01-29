using GameStore.Domain;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Data;

public class GameStoreDbContext : DbContext
{
    public GameStoreDbContext(DbContextOptions<GameStoreDbContext> options) : base(options)
    {
    }

    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Game>().HasData(
            new Game { Id = 1, Title = "The Legend of Zelda: Breath of the Wild", Genre = "Action-Adventure", Price = 59.99M, ReleaseDate = new DateOnly(2017, 3, 3) },
            new Game { Id = 2, Title = "God of War", Genre = "Action", Price = 49.99M, ReleaseDate = new DateOnly(2018, 4, 20) },
            new Game { Id = 3, Title = "Red Dead Redemption 2", Genre = "Action-Adventure", Price = 39.99M, ReleaseDate = new DateOnly(2018, 10, 26) }
        );
    }
}
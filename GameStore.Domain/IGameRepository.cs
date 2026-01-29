namespace GameStore.Domain;

public interface IGameRepository

{
    Task<List<Game>> GetAllGamesAsync();
    Task<Game?> GetGameByIdAsync(int id);

    Task AddGameAsync(Game game);

    Task DeleteGameAsync(int id);
    Task BulkAddGamesAsync(List<Game> games);
} 
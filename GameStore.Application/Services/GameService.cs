
using GameStore.Application;
using GameStore.Domain;

namespace GameStore.Application.Services;

public class GameService
{
    private readonly IGameRepository _repository;
     private readonly CsvParserService _csvParserService;

    public GameService(IGameRepository repository, CsvParserService csvParserService)
    {
        _repository = repository;
        _csvParserService = csvParserService;
    }

    public async Task<List<GameDto>> GetAllGamesAsync()
    {
        var games = await _repository.GetAllGamesAsync();
        return games.Select(g => new GameDto(g.Id, g.Title, g.Genre, g.Price, g.ReleaseDate)).ToList();
    }

    public async Task<GameDto?> GetGameByIdAsync(int id)
    {
        var game = await _repository.GetGameByIdAsync(id);
        return game == null ? null : new GameDto(game.Id, game.Title, game.Genre, game.Price, game.ReleaseDate);
    }

    public async Task<int> BulkUploadGamesAsync(Stream csvStream)
    {
        var csvRecords = _csvParserService.ParseCsv(csvStream);
        
        var games = csvRecords.Select(r => new Game
        {
            Title = r.Title ?? string.Empty,
            Genre = r.Genre ?? string.Empty,
            Price = r.Price,
            ReleaseDate = r.ReleaseDate
        }).ToList();

        await _repository.BulkAddGamesAsync(games);
        
        return games.Count;
    }
}

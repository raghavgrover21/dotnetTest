using GameStore.Domain;
using System.Globalization;

namespace GameStore.Application.Services;

public class CsvParserService
{
    public List<GameCsvRecord> ParseCsv(Stream csvStream)
    {
        var games = new List<GameCsvRecord>();

        using (var reader = new StreamReader(csvStream))
        {
            string? line;
            bool isHeader = true;
            Console.WriteLine(reader);
            while ((line = reader.ReadLine()) != null)
            {
                // Console.WriteLine()
                if (isHeader)
                {
                    
                    isHeader = false;
                    continue;
                }

                var parts = line.Split(',');

                if (parts.Length < 4)
                    continue;

                if (string.IsNullOrWhiteSpace(parts[0]) || 
                    string.IsNullOrWhiteSpace(parts[1]) ||
                    !decimal.TryParse(parts[2], out var price) ||
                    !DateOnly.TryParse(parts[3], CultureInfo.InvariantCulture, DateTimeStyles.None, out var releaseDate))
                {
                    continue;
                }
                Console.WriteLine(new {
                    Title = parts[0].Trim(),
                    Genre = parts[1].Trim(),
                    Price = price,
                    ReleaseDate = releaseDate
                });

                games.Add(new GameCsvRecord
                {
                    Title = parts[0].Trim(),
                    Genre = parts[1].Trim(),
                    Price = price,
                    ReleaseDate = releaseDate
                });
            }
        }

        return games;
    }
}
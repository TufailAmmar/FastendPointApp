using FastendPointApp.Models;

namespace FastendPointApp.Repositories;

/// <summary>
/// In-memory implementation of video game repository
/// </summary>
public class VideoGameRepository : IVideoGameRepository
{
    private readonly List<VideoGame> _videoGames = new();
    private int _nextId = 1;

    /// <summary>
    /// Initializes a new instance of the <see cref="VideoGameRepository"/> class with sample data
    /// </summary>
    public VideoGameRepository()
    {
        // Seed with sample data
        _videoGames.AddRange(new[]
        {
            new VideoGame { Id = _nextId++, Title = "The Legend of Zelda: Breath of the Wild", Genre = "Action-Adventure", Publisher = "Nintendo", ReleaseYear = 2017, Price = 59.99m },
            new VideoGame { Id = _nextId++, Title = "God of War", Genre = "Action-Adventure", Publisher = "Sony Interactive Entertainment", ReleaseYear = 2018, Price = 49.99m },
            new VideoGame { Id = _nextId++, Title = "Elden Ring", Genre = "Action RPG", Publisher = "Bandai Namco", ReleaseYear = 2022, Price = 59.99m }
        });
    }

    /// <inheritdoc/>
    public Task<IEnumerable<VideoGame>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<VideoGame>>(_videoGames);
    }

    /// <inheritdoc/>
    public Task<VideoGame?> GetByIdAsync(int id)
    {
        var videoGame = _videoGames.FirstOrDefault(vg => vg.Id == id);
        return Task.FromResult(videoGame);
    }

    /// <inheritdoc/>
    public Task<VideoGame> CreateAsync(VideoGame videoGame)
    {
        videoGame.Id = _nextId++;
        _videoGames.Add(videoGame);
        return Task.FromResult(videoGame);
    }

    /// <inheritdoc/>
    public Task<VideoGame?> UpdateAsync(VideoGame videoGame)
    {
        var existingGame = _videoGames.FirstOrDefault(vg => vg.Id == videoGame.Id);
        if (existingGame == null)
        {
            return Task.FromResult<VideoGame?>(null);
        }

        existingGame.Title = videoGame.Title;
        existingGame.Genre = videoGame.Genre;
        existingGame.Publisher = videoGame.Publisher;
        existingGame.ReleaseYear = videoGame.ReleaseYear;
        existingGame.Price = videoGame.Price;

        return Task.FromResult<VideoGame?>(existingGame);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAsync(int id)
    {
        var videoGame = _videoGames.FirstOrDefault(vg => vg.Id == id);
        if (videoGame == null)
        {
            return Task.FromResult(false);
        }

        _videoGames.Remove(videoGame);
        return Task.FromResult(true);
    }
}

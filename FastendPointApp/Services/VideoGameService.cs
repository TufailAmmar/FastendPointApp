using FastendPointApp.Models;
using FastendPointApp.Repositories;

namespace FastendPointApp.Services;

/// <summary>
/// Service implementation for video game business logic
/// </summary>
public class VideoGameService : IVideoGameService
{
    private readonly IVideoGameRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="VideoGameService"/> class
    /// </summary>
    /// <param name="repository">The video game repository</param>
    public VideoGameService(IVideoGameRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<VideoGame>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    /// <inheritdoc/>
    public async Task<VideoGame?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    /// <inheritdoc/>
    public async Task<VideoGame> CreateAsync(VideoGame videoGame)
    {
        // Add business logic/validation here if needed
        return await _repository.CreateAsync(videoGame);
    }

    /// <inheritdoc/>
    public async Task<VideoGame?> UpdateAsync(VideoGame videoGame)
    {
        // Add business logic/validation here if needed
        return await _repository.UpdateAsync(videoGame);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        // Add business logic/validation here if needed
        return await _repository.DeleteAsync(id);
    }
}

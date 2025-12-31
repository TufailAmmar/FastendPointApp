using FastendPointApp.Models;

namespace FastendPointApp.Repositories;

/// <summary>
/// Repository interface for video game operations
/// </summary>
public interface IVideoGameRepository
{
    /// <summary>
    /// Gets all video games
    /// </summary>
    /// <returns>Collection of all video games</returns>
    Task<IEnumerable<VideoGame>> GetAllAsync();

    /// <summary>
    /// Gets a video game by its identifier
    /// </summary>
    /// <param name="id">The video game identifier</param>
    /// <returns>The video game if found, null otherwise</returns>
    Task<VideoGame?> GetByIdAsync(int id);

    /// <summary>
    /// Creates a new video game
    /// </summary>
    /// <param name="videoGame">The video game to create</param>
    /// <returns>The created video game with generated ID</returns>
    Task<VideoGame> CreateAsync(VideoGame videoGame);

    /// <summary>
    /// Updates an existing video game
    /// </summary>
    /// <param name="videoGame">The video game to update</param>
    /// <returns>The updated video game if found, null otherwise</returns>
    Task<VideoGame?> UpdateAsync(VideoGame videoGame);

    /// <summary>
    /// Deletes a video game by its identifier
    /// </summary>
    /// <param name="id">The video game identifier</param>
    /// <returns>True if deleted, false if not found</returns>
    Task<bool> DeleteAsync(int id);
}

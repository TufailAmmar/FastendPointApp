using FastendPointApp.Models;

namespace FastendPointApp.Features.VideoGames.Update;

/// <summary>
/// Response model for updating a video game
/// </summary>
public class UpdateVideoGameResponse
{
    /// <summary>
    /// Gets or sets the updated video game
    /// </summary>
    public VideoGame VideoGame { get; set; } = null!;
}

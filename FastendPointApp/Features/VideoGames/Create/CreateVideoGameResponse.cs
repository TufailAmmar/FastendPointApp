using FastendPointApp.Models;

namespace FastendPointApp.Features.VideoGames.Create;

/// <summary>
/// Response model for creating a video game
/// </summary>
public class CreateVideoGameResponse
{
    /// <summary>
    /// Gets or sets the created video game
    /// </summary>
    public VideoGame VideoGame { get; set; } = null!;
}

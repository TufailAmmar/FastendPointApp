using FastendPointApp.Models;

namespace FastendPointApp.Features.VideoGames.GetById;

/// <summary>
/// Response model for getting a video game by ID
/// </summary>
public class GetVideoGameByIdResponse
{
    /// <summary>
    /// Gets or sets the video game
    /// </summary>
    public VideoGame? VideoGame { get; set; }
}

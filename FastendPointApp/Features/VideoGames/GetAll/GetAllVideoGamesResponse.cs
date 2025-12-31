using FastendPointApp.Models;

namespace FastendPointApp.Features.VideoGames.GetAll;

/// <summary>
/// Response model for getting all video games
/// </summary>
public class GetAllVideoGamesResponse
{
    /// <summary>
    /// Gets or sets the collection of video games
    /// </summary>
    public IEnumerable<VideoGame> VideoGames { get; set; } = Enumerable.Empty<VideoGame>();
}

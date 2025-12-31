namespace FastendPointApp.Features.VideoGames.GetById;

/// <summary>
/// Request model for getting a video game by ID
/// </summary>
public class GetVideoGameByIdRequest
{
    /// <summary>
    /// Gets or sets the video game identifier
    /// </summary>
    public int Id { get; set; }
}

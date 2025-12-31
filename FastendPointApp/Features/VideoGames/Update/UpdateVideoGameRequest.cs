namespace FastendPointApp.Features.VideoGames.Update;

/// <summary>
/// Request model for updating a video game
/// </summary>
public class UpdateVideoGameRequest
{
    /// <summary>
    /// Gets or sets the video game identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the video game
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the genre of the video game
    /// </summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the publisher of the video game
    /// </summary>
    public string Publisher { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the release year of the video game
    /// </summary>
    public int ReleaseYear { get; set; }

    /// <summary>
    /// Gets or sets the price of the video game
    /// </summary>
    public decimal Price { get; set; }
}

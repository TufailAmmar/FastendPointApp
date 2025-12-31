namespace FastendPointApp.Models;

/// <summary>
/// Represents a video game entity
/// </summary>
public class VideoGame
{
    /// <summary>
    /// Gets or sets the unique identifier for the video game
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

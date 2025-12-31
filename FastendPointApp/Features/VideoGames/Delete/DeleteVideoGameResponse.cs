namespace FastendPointApp.Features.VideoGames.Delete;

/// <summary>
/// Response model for deleting a video game
/// </summary>
public class DeleteVideoGameResponse
{
    /// <summary>
    /// Gets or sets a value indicating whether the deletion was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

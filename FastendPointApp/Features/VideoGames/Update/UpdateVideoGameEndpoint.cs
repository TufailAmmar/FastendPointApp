using FastEndpoints;
using FastendPointApp.Models;
using FastendPointApp.Services;

namespace FastendPointApp.Features.VideoGames.Update;

/// <summary>
/// Endpoint for updating a video game
/// </summary>
public class UpdateVideoGameEndpoint : Endpoint<UpdateVideoGameRequest, UpdateVideoGameResponse>
{
    private readonly IVideoGameService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateVideoGameEndpoint"/> class
    /// </summary>
    /// <param name="service">The video game service</param>
    public UpdateVideoGameEndpoint(IVideoGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Configures the endpoint
    /// </summary>
    public override void Configure()
    {
        Put("/api/videogames/{id}");
        AllowAnonymous();
    }

    /// <summary>
    /// Handles the request to update a video game
    /// </summary>
    /// <param name="req">The request</param>
    /// <param name="ct">Cancellation token</param>
    public override async Task HandleAsync(UpdateVideoGameRequest req, CancellationToken ct)
    {
        var videoGame = new VideoGame
        {
            Id = req.Id,
            Title = req.Title,
            Genre = req.Genre,
            Publisher = req.Publisher,
            ReleaseYear = req.ReleaseYear,
            Price = req.Price
        };

        var updatedGame = await _service.UpdateAsync(videoGame);

        if (updatedGame == null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendOkAsync(new UpdateVideoGameResponse { VideoGame = updatedGame }, ct);
    }
}

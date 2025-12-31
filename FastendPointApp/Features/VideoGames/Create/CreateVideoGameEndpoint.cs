using FastEndpoints;
using FastendPointApp.Models;
using FastendPointApp.Services;

namespace FastendPointApp.Features.VideoGames.Create;

/// <summary>
/// Endpoint for creating a new video game
/// </summary>
public class CreateVideoGameEndpoint : Endpoint<CreateVideoGameRequest, CreateVideoGameResponse>
{
    private readonly IVideoGameService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateVideoGameEndpoint"/> class
    /// </summary>
    /// <param name="service">The video game service</param>
    public CreateVideoGameEndpoint(IVideoGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Configures the endpoint
    /// </summary>
    public override void Configure()
    {
        Post("/api/videogames");
        AllowAnonymous();
    }

    /// <summary>
    /// Handles the request to create a new video game
    /// </summary>
    /// <param name="req">The request</param>
    /// <param name="ct">Cancellation token</param>
    public override async Task HandleAsync(CreateVideoGameRequest req, CancellationToken ct)
    {
        var videoGame = new VideoGame
        {
            Title = req.Title,
            Genre = req.Genre,
            Publisher = req.Publisher,
            ReleaseYear = req.ReleaseYear,
            Price = req.Price
        };

        var createdGame = await _service.CreateAsync(videoGame);

        await SendCreatedAtAsync<GetById.GetVideoGameByIdEndpoint>(
            new { id = createdGame.Id },
            new CreateVideoGameResponse { VideoGame = createdGame },
            cancellation: ct);
    }
}

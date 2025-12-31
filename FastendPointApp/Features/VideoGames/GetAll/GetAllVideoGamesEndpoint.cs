using FastEndpoints;
using FastendPointApp.Services;

namespace FastendPointApp.Features.VideoGames.GetAll;

/// <summary>
/// Endpoint for getting all video games
/// </summary>
public class GetAllVideoGamesEndpoint : EndpointWithoutRequest<GetAllVideoGamesResponse>
{
    private readonly IVideoGameService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllVideoGamesEndpoint"/> class
    /// </summary>
    /// <param name="service">The video game service</param>
    public GetAllVideoGamesEndpoint(IVideoGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Configures the endpoint
    /// </summary>
    public override void Configure()
    {
        Get("/api/videogames");
        AllowAnonymous();
    }

    /// <summary>
    /// Handles the request to get all video games
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    public override async Task HandleAsync(CancellationToken ct)
    {
        var videoGames = await _service.GetAllAsync();
        await SendOkAsync(new GetAllVideoGamesResponse { VideoGames = videoGames }, ct);
    }
}

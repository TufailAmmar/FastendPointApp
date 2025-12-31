using FastEndpoints;
using FastendPointApp.Services;

namespace FastendPointApp.Features.VideoGames.GetById;

/// <summary>
/// Endpoint for getting a video game by ID
/// </summary>
public class GetVideoGameByIdEndpoint : Endpoint<GetVideoGameByIdRequest, GetVideoGameByIdResponse>
{
    private readonly IVideoGameService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetVideoGameByIdEndpoint"/> class
    /// </summary>
    /// <param name="service">The video game service</param>
    public GetVideoGameByIdEndpoint(IVideoGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Configures the endpoint
    /// </summary>
    public override void Configure()
    {
        Get("/api/videogames/{id}");
        AllowAnonymous();
    }

    /// <summary>
    /// Handles the request to get a video game by ID
    /// </summary>
    /// <param name="req">The request</param>
    /// <param name="ct">Cancellation token</param>
    public override async Task HandleAsync(GetVideoGameByIdRequest req, CancellationToken ct)
    {
        var videoGame = await _service.GetByIdAsync(req.Id);
        
        if (videoGame == null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendOkAsync(new GetVideoGameByIdResponse { VideoGame = videoGame }, ct);
    }
}

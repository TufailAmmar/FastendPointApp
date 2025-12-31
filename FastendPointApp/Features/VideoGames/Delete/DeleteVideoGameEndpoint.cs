using FastEndpoints;
using FastendPointApp.Services;

namespace FastendPointApp.Features.VideoGames.Delete;

/// <summary>
/// Endpoint for deleting a video game
/// </summary>
public class DeleteVideoGameEndpoint : Endpoint<DeleteVideoGameRequest, DeleteVideoGameResponse>
{
    private readonly IVideoGameService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteVideoGameEndpoint"/> class
    /// </summary>
    /// <param name="service">The video game service</param>
    public DeleteVideoGameEndpoint(IVideoGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Configures the endpoint
    /// </summary>
    public override void Configure()
    {
        Delete("/api/videogames/{id}");
        AllowAnonymous();
    }

    /// <summary>
    /// Handles the request to delete a video game
    /// </summary>
    /// <param name="req">The request</param>
    /// <param name="ct">Cancellation token</param>
    public override async Task HandleAsync(DeleteVideoGameRequest req, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(req.Id);

        if (!result)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendOkAsync(new DeleteVideoGameResponse 
        { 
            Success = true, 
            Message = "Video game deleted successfully" 
        }, ct);
    }
}

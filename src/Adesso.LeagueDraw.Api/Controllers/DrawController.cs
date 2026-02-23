using Adesso.LeagueDraw.Application.Draw;
using Microsoft.AspNetCore.Mvc;

namespace Adesso.LeagueDraw.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DrawController : ControllerBase
{
    private readonly DrawService _drawService;

    public DrawController(DrawService drawService)
    {
        _drawService = drawService;
    }

    /// <summary>
    /// Performs the Adesso World League draw and returns group assignments.
    /// Group count must be 4 or 8. Each group will have one team per country (round-robin).
    /// </summary>
    /// <param name="request">Group count (4 or 8) and drawer first/last name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Draw result with groups and teams.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(DrawResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DrawResponse>> PostDraw([FromBody] DrawRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest("Request body is required.");

        if (!DrawService.IsValidGroupCount(request.GroupCount))
            return BadRequest(new { error = "Group count must be 4 or 8." });

        var firstName = request.FirstName?.Trim() ?? string.Empty;
        var lastName = request.LastName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return BadRequest(new { error = "First name and last name are required." });

        try
        {
            var result = await _drawService.PerformDrawAsync(
                new DrawRequest
                {
                    GroupCount = request.GroupCount,
                    FirstName = firstName,
                    LastName = lastName
                },
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
        }
    }
}

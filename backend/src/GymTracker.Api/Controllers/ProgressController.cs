using GymTracker.Api.Extensions;
using GymTracker.Application.Progress.Contracts;
using GymTracker.Application.Progress.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/progress")]
public sealed class ProgressController(
    IProgressService progressService)
    : ControllerBase
{
    [HttpGet("monthly")]
    [ProducesResponseType<MonthlyProgressResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MonthlyProgressResponse>>
        GetMonthly(
            [FromQuery] MonthlyProgressQuery query,
            CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query,
                cancellationToken);

        return Ok(response);
    }
}

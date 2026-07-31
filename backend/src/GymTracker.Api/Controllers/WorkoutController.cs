using GymTracker.Api.Extensions;
using GymTracker.Application.Workouts.Contracts;
using GymTracker.Application.Workouts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/workouts")]
public sealed class WorkoutsController(
    IWorkoutService workoutService)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<WorkoutResponse>(
        StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<WorkoutResponse>> Create(
        [FromBody] CreateWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        WorkoutResponse response =
            await workoutService.CreateAsync(
                userId,
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { workoutId = response.Id },
            response);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkoutResponse>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    public async Task<
        ActionResult<IReadOnlyList<WorkoutResponse>>> GetAll(
        [FromQuery] WorkoutQueryParameters query,
        CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        IReadOnlyList<WorkoutResponse> response =
            await workoutService.GetAllAsync(
                userId,
                query,
                cancellationToken);

        return Ok(response);
    }

    [HttpGet("{workoutId:guid}")]
    [ProducesResponseType<WorkoutResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkoutResponse>> GetById(
        Guid workoutId,
        CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        WorkoutResponse response =
            await workoutService.GetByIdAsync(
                userId,
                workoutId,
                cancellationToken);

        return Ok(response);
    }

    [HttpPut("{workoutId:guid}")]
    [ProducesResponseType<WorkoutResponse>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkoutResponse>> Update(
        Guid workoutId,
        [FromBody] UpdateWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        WorkoutResponse response =
            await workoutService.UpdateAsync(
                userId,
                workoutId,
                request,
                cancellationToken);

        return Ok(response);
    }

    [HttpDelete("{workoutId:guid}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid workoutId,
        CancellationToken cancellationToken)
    {
        Guid userId = User.GetRequiredUserId();

        await workoutService.DeleteAsync(
            userId,
            workoutId,
            cancellationToken);

        return NoContent();
    }
}

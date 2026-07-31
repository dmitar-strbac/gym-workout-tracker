using GymTracker.Application.Progress.Contracts;

namespace GymTracker.Application.Progress.Interfaces;

public interface IProgressService
{
    Task<MonthlyProgressResponse> GetMonthlyAsync(
        Guid userId,
        MonthlyProgressQuery query,
        CancellationToken cancellationToken = default);
}

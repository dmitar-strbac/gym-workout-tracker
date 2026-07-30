using System.ComponentModel.DataAnnotations;

namespace GymTracker.Application.Authentication.Contracts;

public sealed record LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; init; }

    [Required]
    [MaxLength(100)]
    public required string Password { get; init; }
}

using System.ComponentModel.DataAnnotations;

namespace GymTracker.Application.Authentication.Contracts;

public sealed record RegisterRequest
{
    [Required]
    [MaxLength(100)]
    public required string FirstName { get; init; }

    [Required]
    [MaxLength(100)]
    public required string LastName { get; init; }

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; init; }

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public required string Password { get; init; }
}

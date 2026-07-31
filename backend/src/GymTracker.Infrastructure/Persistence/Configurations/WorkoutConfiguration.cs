using GymTracker.Domain.Workouts;
using GymTracker.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Infrastructure.Persistence.Configurations;

public sealed class WorkoutConfiguration
    : IEntityTypeConfiguration<Workout>
{
    public void Configure(
        EntityTypeBuilder<Workout> builder)
    {
        builder.ToTable(
            "Workouts",
            table =>
            {
                table.HasCheckConstraint(
                    "CK_Workouts_DurationMinutes",
                    "\"DurationMinutes\" BETWEEN 1 AND 1440");

                table.HasCheckConstraint(
                    "CK_Workouts_CaloriesBurned",
                    "\"CaloriesBurned\" BETWEEN 0 AND 10000");

                table.HasCheckConstraint(
                    "CK_Workouts_Difficulty",
                    "\"Difficulty\" BETWEEN 1 AND 10");

                table.HasCheckConstraint(
                    "CK_Workouts_Fatigue",
                    "\"Fatigue\" BETWEEN 1 AND 10");

                table.HasCheckConstraint(
                    "CK_Workouts_Type",
                    "\"Type\" IN (1, 2, 3)");
            });

        builder.HasKey(workout => workout.Id);

        builder.Property(workout => workout.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(workout =>
                workout.DurationMinutes)
            .IsRequired();

        builder.Property(workout =>
                workout.CaloriesBurned)
            .IsRequired();

        builder.Property(workout =>
                workout.Difficulty)
            .IsRequired();

        builder.Property(workout =>
                workout.Fatigue)
            .IsRequired();

        builder.Property(workout =>
                workout.PerformedAt)
            .IsRequired();

        builder.Property(workout =>
                workout.Notes)
            .HasMaxLength(1000);

        builder.Property(workout =>
                workout.CreatedAtUtc)
            .IsRequired();

        builder.Property(workout =>
                workout.UpdatedAtUtc);

        builder.HasIndex(workout => new
        {
            workout.UserId,
            workout.PerformedAt,
        });

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(workout =>
                workout.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

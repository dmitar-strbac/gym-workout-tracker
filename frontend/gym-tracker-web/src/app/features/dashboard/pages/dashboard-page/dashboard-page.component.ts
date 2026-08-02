import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/auth/services/auth.service';
import { Workout } from '../../../workouts/models/workout.model';
import { WorkoutService } from '../../../workouts/services/workout.service';
import { getWorkoutTypeLabel } from '../../../workouts/utils/workout-type.util';

@Component({
  selector: 'app-dashboard-page',
  imports: [RouterLink, DatePipe],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPageComponent implements OnInit {
  private readonly workoutService =
    inject(WorkoutService);

  readonly authService = inject(AuthService);

  readonly workouts = signal<Workout[]>([]);
  readonly loading = signal(true);

  readonly recentWorkouts = computed(() =>
    this.workouts().slice(0, 3),
  );

  readonly totalDuration = computed(() =>
    this.workouts().reduce(
      (sum, workout) => sum + workout.durationMinutes,
      0,
    ),
  );

  readonly totalCalories = computed(() =>
    this.workouts().reduce(
      (sum, workout) => sum + workout.caloriesBurned,
      0,
    ),
  );

  ngOnInit(): void {
    const now = new Date();
    const from = new Date(now);
    from.setDate(from.getDate() - 30);

    this.workoutService
      .getAll({
        from: from.toISOString(),
        to: now.toISOString(),
      })
      .subscribe({
        next: (workouts) => {
          this.workouts.set(workouts);
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
        },
      });
  }

  getTypeLabel(workout: Workout): string {
    return getWorkoutTypeLabel(workout.type);
  }
}

import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { finalize } from 'rxjs';
import { getApiErrorMessage } from '../../../../core/http/api-error.util';
import { ToastService } from '../../../../shared/services/toast.service';
import { DeleteWorkoutDialogComponent } from '../../components/delete-workout-dialog/delete-workout-dialog.component';
import { WorkoutCardComponent } from '../../components/workout-card/workout-card.component';
import { WorkoutFiltersComponent } from '../../components/workout-filters/workout-filters.component';
import { WorkoutFormDialogComponent } from '../../components/workout-form-dialog/workout-form-dialog.component';
import { WorkoutListSkeletonComponent } from '../../components/workout-list-skeleton/workout-list-skeleton.component';
import { WorkoutPeriod, WorkoutQuery } from '../../models/workout-query.model';
import { WorkoutRequest } from '../../models/workout-request.model';
import { WorkoutType } from '../../models/workout-type.model';
import { Workout } from '../../models/workout.model';
import { WorkoutService } from '../../services/workout.service';

const INITIAL_VISIBLE_WORKOUTS = 6;
const WORKOUTS_PER_LOAD = 6;

@Component({
  selector: 'app-workouts-page',
  imports: [
    WorkoutCardComponent,
    WorkoutFiltersComponent,
    WorkoutFormDialogComponent,
    DeleteWorkoutDialogComponent,
    WorkoutListSkeletonComponent,
  ],
  templateUrl: './workouts-page.component.html',
  styleUrl: './workouts-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkoutsPageComponent implements OnInit {
  private readonly workoutService = inject(WorkoutService);

  private readonly toastService = inject(ToastService);

  readonly workouts = signal<Workout[]>([]);
  readonly loading = signal(true);
  readonly loadError = signal<string | null>(null);

  readonly selectedType = signal<WorkoutType | null>(null);

  readonly selectedPeriod = signal<WorkoutPeriod>('all');

  readonly formOpen = signal(false);
  readonly editingWorkout = signal<Workout | null>(null);
  readonly formSubmitting = signal(false);
  readonly formError = signal<string | null>(null);

  readonly deletingWorkout = signal<Workout | null>(null);
  readonly deleting = signal(false);

  readonly totalDuration = computed(() =>
    this.workouts().reduce((total, workout) => total + workout.durationMinutes, 0),
  );

  readonly totalCalories = computed(() =>
    this.workouts().reduce((total, workout) => total + workout.caloriesBurned, 0),
  );

  readonly averageDifficulty = computed(() => {
    const workouts = this.workouts();

    if (workouts.length === 0) {
      return 0;
    }

    const total = workouts.reduce((sum, workout) => sum + workout.difficulty, 0);

    return Math.round((total / workouts.length) * 10) / 10;
  });

  readonly totalDurationLabel = computed(() => {
    const totalMinutes = this.totalDuration();
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;

    if (hours === 0) {
      return `${minutes}m`;
    }

    return `${hours}h ${minutes}m`;
  });

  readonly workoutsPerLoad = WORKOUTS_PER_LOAD;

  readonly visibleWorkoutCount = signal(INITIAL_VISIBLE_WORKOUTS);

  readonly visibleWorkouts = computed(() => this.workouts().slice(0, this.visibleWorkoutCount()));

  readonly hasMoreWorkouts = computed(() => this.visibleWorkoutCount() < this.workouts().length);

  readonly canShowLess = computed(() => this.visibleWorkoutCount() > INITIAL_VISIBLE_WORKOUTS);

  readonly remainingWorkoutCount = computed(() =>
    Math.max(this.workouts().length - this.visibleWorkoutCount(), 0),
  );

  ngOnInit(): void {
    this.loadWorkouts();
  }

  changeType(type: WorkoutType | null): void {
    this.selectedType.set(type);
    this.visibleWorkoutCount.set(INITIAL_VISIBLE_WORKOUTS);
    this.loadWorkouts();
  }

  changePeriod(period: WorkoutPeriod): void {
    this.selectedPeriod.set(period);
    this.visibleWorkoutCount.set(INITIAL_VISIBLE_WORKOUTS);
    this.loadWorkouts();
  }

  openCreateDialog(): void {
    this.editingWorkout.set(null);
    this.formError.set(null);
    this.formOpen.set(true);
  }

  openEditDialog(workout: Workout): void {
    this.editingWorkout.set(workout);
    this.formError.set(null);
    this.formOpen.set(true);
  }

  closeFormDialog(): void {
    if (!this.formSubmitting()) {
      this.formOpen.set(false);
      this.editingWorkout.set(null);
      this.formError.set(null);
    }
  }

  saveWorkout(request: WorkoutRequest): void {
    const editingWorkout = this.editingWorkout();

    this.formSubmitting.set(true);
    this.formError.set(null);

    const operation = editingWorkout
      ? this.workoutService.update(editingWorkout.id, request)
      : this.workoutService.create(request);

    operation.pipe(finalize(() => this.formSubmitting.set(false))).subscribe({
      next: () => {
        this.formOpen.set(false);
        this.editingWorkout.set(null);

        this.toastService.success(
          editingWorkout ? 'Workout updated' : 'Workout recorded',
          editingWorkout
            ? 'Your workout changes have been saved.'
            : 'Your new workout has been added to your history.',
        );

        this.loadWorkouts(false);
      },
      error: (error: unknown) => {
        this.formError.set(getApiErrorMessage(error, 'The workout could not be saved.'));
      },
    });
  }

  requestDelete(workout: Workout): void {
    this.deletingWorkout.set(workout);
  }

  cancelDelete(): void {
    if (!this.deleting()) {
      this.deletingWorkout.set(null);
    }
  }

  confirmDelete(): void {
    const workout = this.deletingWorkout();

    if (!workout) {
      return;
    }

    this.deleting.set(true);

    this.workoutService
      .delete(workout.id)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: () => {
          this.deletingWorkout.set(null);

          this.toastService.success(
            'Workout deleted',
            'The workout has been removed from your history.',
          );

          this.loadWorkouts(false);
        },
        error: (error: unknown) => {
          this.deletingWorkout.set(null);

          this.toastService.error(
            'Delete failed',
            getApiErrorMessage(error, 'The workout could not be deleted.'),
          );
        },
      });
  }

  loadWorkouts(showLoading = true): void {
    if (showLoading) {
      this.loading.set(true);
    }

    this.loadError.set(null);

    this.workoutService
      .getAll(this.createQuery())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (workouts) => {
          this.workouts.set(workouts);

          this.visibleWorkoutCount.set(Math.min(INITIAL_VISIBLE_WORKOUTS, workouts.length));
        },
        error: (error: unknown) => {
          this.workouts.set([]);

          this.loadError.set(getApiErrorMessage(error, 'Your workouts could not be loaded.'));
        },
      });
  }

  loadMore(): void {
    this.visibleWorkoutCount.update((currentCount) =>
      Math.min(currentCount + WORKOUTS_PER_LOAD, this.workouts().length),
    );
  }

  showLess(): void {
    this.visibleWorkoutCount.set(INITIAL_VISIBLE_WORKOUTS);

    document.querySelector('.workout-section')?.scrollIntoView({
      behavior: 'smooth',
      block: 'start',
    });
  }

  private createQuery(): WorkoutQuery {
    const query: WorkoutQuery = {};

    const type = this.selectedType();

    if (type) {
      query.type = type;
    }

    const range = createDateRange(this.selectedPeriod());

    if (range) {
      query.from = range.from;
      query.to = range.to;
    }

    return query;
  }
}

function createDateRange(period: WorkoutPeriod): { from: string; to: string } | null {
  if (period === 'all') {
    return null;
  }

  const now = new Date();
  const to = new Date(now);

  if (period === 'last7Days') {
    const from = new Date(now);
    from.setDate(from.getDate() - 7);

    return {
      from: from.toISOString(),
      to: to.toISOString(),
    };
  }

  if (period === 'last30Days') {
    const from = new Date(now);
    from.setDate(from.getDate() - 30);

    return {
      from: from.toISOString(),
      to: to.toISOString(),
    };
  }

  const from = new Date(now.getFullYear(), now.getMonth(), 1);

  const nextMonth = new Date(now.getFullYear(), now.getMonth() + 1, 1);

  return {
    from: from.toISOString(),
    to: nextMonth.toISOString(),
  };
}

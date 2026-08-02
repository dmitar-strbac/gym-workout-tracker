import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  input,
  output,
  signal,
} from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { WorkoutRequest } from '../../models/workout-request.model';
import {
  WORKOUT_TYPES,
  WorkoutType,
} from '../../models/workout-type.model';
import { Workout } from '../../models/workout.model';
import { getWorkoutTypeLabel } from '../../utils/workout-type.util';

interface WorkoutForm {
  type: FormControl<WorkoutType>;
  durationMinutes: FormControl<number>;
  caloriesBurned: FormControl<number>;
  difficulty: FormControl<number>;
  fatigue: FormControl<number>;
  performedAt: FormControl<string>;
  notes: FormControl<string>;
}

@Component({
  selector: 'app-workout-form-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './workout-form-dialog.component.html',
  styleUrl: './workout-form-dialog.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkoutFormDialogComponent {
  readonly workout = input<Workout | null>(null);
  readonly submitting = input(false);
  readonly serverError = input<string | null>(null);

  readonly closed = output<void>();
  readonly submitted = output<WorkoutRequest>();

  readonly workoutTypes = WORKOUT_TYPES;

  readonly difficultyValues = [
    1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
  ];

  readonly fatigueValues = [
    1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
  ];

  readonly notesLength = signal(0);

  readonly editing = computed(
    () => this.workout() !== null,
  );

  readonly form = new FormGroup<WorkoutForm>({
    type: new FormControl<WorkoutType>(
      'strengthTraining',
      {
        nonNullable: true,
        validators: [Validators.required],
      },
    ),
    durationMinutes: new FormControl(60, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(1),
        Validators.max(1440),
      ],
    }),
    caloriesBurned: new FormControl(0, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(0),
        Validators.max(10000),
      ],
    }),
    difficulty: new FormControl(5, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(1),
        Validators.max(10),
      ],
    }),
    fatigue: new FormControl(5, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(1),
        Validators.max(10),
      ],
    }),
    performedAt: new FormControl(
      getCurrentLocalDateTime(),
      {
        nonNullable: true,
        validators: [
          Validators.required,
          notInFutureValidator,
        ],
      },
    ),
    notes: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(1000)],
    }),
  });

  constructor() {
    effect(() => {
      const workout = this.workout();

      if (workout) {
        this.form.setValue({
          type: workout.type,
          durationMinutes: workout.durationMinutes,
          caloriesBurned: workout.caloriesBurned,
          difficulty: workout.difficulty,
          fatigue: workout.fatigue,
          performedAt: toLocalDateTimeInput(
            workout.performedAt,
          ),
          notes: workout.notes ?? '',
        });

        this.notesLength.set(
          workout.notes?.length ?? 0,
        );

        return;
      }

      this.form.reset({
        type: 'strengthTraining',
        durationMinutes: 60,
        caloriesBurned: 0,
        difficulty: 5,
        fatigue: 5,
        performedAt: getCurrentLocalDateTime(),
        notes: '',
      });

      this.notesLength.set(0);
    });
  }

  getTypeLabel(type: WorkoutType): string {
    return getWorkoutTypeLabel(type);
  }

  updateNotesLength(): void {
    this.notesLength.set(
      this.form.controls.notes.value.length,
    );
  }

  close(): void {
    if (!this.submitting()) {
      this.closed.emit();
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    const request: WorkoutRequest = {
      type: value.type,
      durationMinutes: value.durationMinutes,
      caloriesBurned: value.caloriesBurned,
      difficulty: value.difficulty,
      fatigue: value.fatigue,
      performedAt: new Date(
        value.performedAt,
      ).toISOString(),
      notes: value.notes.trim() || null,
    };

    this.submitted.emit(request);
  }
}

function getCurrentLocalDateTime(): string {
  return toLocalDateTimeInput(new Date().toISOString());
}

function toLocalDateTimeInput(
  isoValue: string,
): string {
  const date = new Date(isoValue);
  const offset = date.getTimezoneOffset() * 60_000;

  return new Date(date.getTime() - offset)
    .toISOString()
    .slice(0, 16);
}

function notInFutureValidator(
  control: FormControl<string>,
): Record<string, boolean> | null {
  if (!control.value) {
    return null;
  }

  const selectedDate = new Date(control.value);

  return selectedDate.getTime() > Date.now()
    ? { futureDate: true }
    : null;
}

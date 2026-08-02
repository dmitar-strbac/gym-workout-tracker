import {
  ChangeDetectionStrategy,
  Component,
  input,
  output,
} from '@angular/core';
import { Workout } from '../../models/workout.model';
import { getWorkoutTypeLabel } from '../../utils/workout-type.util';

@Component({
  selector: 'app-delete-workout-dialog',
  templateUrl: './delete-workout-dialog.component.html',
  styleUrl: './delete-workout-dialog.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeleteWorkoutDialogComponent {
  readonly workout = input.required<Workout>();
  readonly deleting = input(false);

  readonly cancelled = output<void>();
  readonly confirmed = output<void>();

  get workoutTypeLabel(): string {
    return getWorkoutTypeLabel(this.workout().type);
  }
}

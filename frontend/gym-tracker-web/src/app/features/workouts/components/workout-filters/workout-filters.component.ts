import {
  ChangeDetectionStrategy,
  Component,
  input,
  output,
} from '@angular/core';
import { WorkoutPeriod } from '../../models/workout-query.model';
import {
  WORKOUT_TYPES,
  WorkoutType,
} from '../../models/workout-type.model';
import { getWorkoutTypeLabel } from '../../utils/workout-type.util';

@Component({
  selector: 'app-workout-filters',
  templateUrl: './workout-filters.component.html',
  styleUrl: './workout-filters.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkoutFiltersComponent {
  readonly selectedType =
    input<WorkoutType | null>(null);

  readonly selectedPeriod =
    input<WorkoutPeriod>('all');

  readonly typeChanged =
    output<WorkoutType | null>();

  readonly periodChanged =
    output<WorkoutPeriod>();

  readonly workoutTypes = WORKOUT_TYPES;

  getTypeLabel(type: WorkoutType): string {
    return getWorkoutTypeLabel(type);
  }
}

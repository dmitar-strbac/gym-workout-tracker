import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  input,
  output,
} from '@angular/core';
import { Workout } from '../../models/workout.model';
import { getWorkoutTypeLabel } from '../../utils/workout-type.util';

@Component({
  selector: 'app-workout-card',
  imports: [DatePipe],
  templateUrl: './workout-card.component.html',
  styleUrl: './workout-card.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkoutCardComponent {
  readonly workout = input.required<Workout>();

  readonly editRequested = output<Workout>();
  readonly deleteRequested = output<Workout>();

  get typeLabel(): string {
    return getWorkoutTypeLabel(this.workout().type);
  }

  get formattedDuration(): string {
    const duration = this.workout().durationMinutes;
    const hours = Math.floor(duration / 60);
    const minutes = duration % 60;

    if (hours === 0) {
      return `${minutes} min`;
    }

    if (minutes === 0) {
      return `${hours} hr`;
    }

    return `${hours}h ${minutes}m`;
  }
}

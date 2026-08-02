import {
  ChangeDetectionStrategy,
  Component,
} from '@angular/core';

@Component({
  selector: 'app-workout-list-skeleton',
  templateUrl: './workout-list-skeleton.component.html',
  styleUrl: './workout-list-skeleton.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkoutListSkeletonComponent {}

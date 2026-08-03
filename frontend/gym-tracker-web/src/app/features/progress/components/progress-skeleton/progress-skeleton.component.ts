import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-progress-skeleton',
  templateUrl: './progress-skeleton.component.html',
  styleUrl: './progress-skeleton.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProgressSkeletonComponent {}

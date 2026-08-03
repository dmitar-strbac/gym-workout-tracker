import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { WeeklyProgress } from '../../models/weekly-progress.model';
import { calculateProgressSummary, formatDuration } from '../../utils/progress.util';

@Component({
  selector: 'app-progress-overview',
  templateUrl: './progress-overview.component.html',
  styleUrl: './progress-overview.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProgressOverviewComponent {
  readonly weeks = input.required<readonly WeeklyProgress[]>();

  readonly summary = computed(() => calculateProgressSummary(this.weeks()));

  readonly durationLabel = computed(() => formatDuration(this.summary().totalDurationMinutes));

  formatAverage(average: number | null): string {
    return average === null ? '—' : `${average}/10`;
  }
}

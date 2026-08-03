import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { WeeklyProgress } from '../../models/weekly-progress.model';
import { formatDuration, getShortDateLabel } from '../../utils/progress.util';

@Component({
  selector: 'app-progress-chart',
  templateUrl: './progress-chart.component.html',
  styleUrl: './progress-chart.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProgressChartComponent {
  readonly weeks = input.required<readonly WeeklyProgress[]>();

  readonly maximumDuration = computed(() => {
    const durations = this.weeks().map((week) => week.totalDurationMinutes);

    return Math.max(...durations, 1);
  });

  getBarHeight(week: WeeklyProgress): number {
    if (week.totalDurationMinutes === 0) {
      return 4;
    }

    return Math.max(12, Math.round((week.totalDurationMinutes / this.maximumDuration()) * 100));
  }

  getDurationLabel(minutes: number): string {
    return formatDuration(minutes);
  }

  getWeekLabel(week: WeeklyProgress): string {
    return `${getShortDateLabel(week.startDate)} – ${getShortDateLabel(week.endDate)}`;
  }
}

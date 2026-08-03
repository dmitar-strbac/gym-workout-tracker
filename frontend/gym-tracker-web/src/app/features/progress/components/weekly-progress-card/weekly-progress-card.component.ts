import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { WeeklyProgress } from '../../models/weekly-progress.model';
import { formatDuration, getShortDateLabel } from '../../utils/progress.util';

@Component({
  selector: 'app-weekly-progress-card',
  templateUrl: './weekly-progress-card.component.html',
  styleUrl: './weekly-progress-card.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WeeklyProgressCardComponent {
  readonly week = input.required<WeeklyProgress>();

  readonly isEmpty = computed(() => this.week().workoutCount === 0);

  readonly durationLabel = computed(() => formatDuration(this.week().totalDurationMinutes));

  readonly dateRangeLabel = computed(
    () => `${getShortDateLabel(this.week().startDate)} – ${getShortDateLabel(this.week().endDate)}`,
  );

  formatAverage(value: number | null): string {
    return value === null ? '—' : value.toFixed(Number.isInteger(value) ? 0 : 2);
  }

  getRatingWidth(value: number | null): number {
    return value === null ? 0 : value * 10;
  }
}

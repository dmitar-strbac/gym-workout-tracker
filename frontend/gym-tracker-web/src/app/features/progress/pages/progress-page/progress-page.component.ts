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
import {
  MonthSelectorComponent,
  SelectedMonth,
} from '../../components/month-selector/month-selector.component';
import { ProgressChartComponent } from '../../components/progress-chart/progress-chart.component';
import { ProgressOverviewComponent } from '../../components/progress-overview/progress-overview.component';
import { ProgressSkeletonComponent } from '../../components/progress-skeleton/progress-skeleton.component';
import { WeeklyProgressCardComponent } from '../../components/weekly-progress-card/weekly-progress-card.component';
import { MonthlyProgress } from '../../models/monthly-progress.model';
import { ProgressService } from '../../services/progress.service';
import { getMonthLabel } from '../../utils/progress.util';

@Component({
  selector: 'app-progress-page',
  imports: [
    MonthSelectorComponent,
    ProgressChartComponent,
    ProgressOverviewComponent,
    ProgressSkeletonComponent,
    WeeklyProgressCardComponent,
  ],
  templateUrl: './progress-page.component.html',
  styleUrl: './progress-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProgressPageComponent implements OnInit {
  private readonly progressService = inject(ProgressService);

  private readonly currentDate = new Date();

  readonly selectedYear = signal(this.currentDate.getFullYear());

  readonly selectedMonth = signal(this.currentDate.getMonth() + 1);

  readonly progress = signal<MonthlyProgress | null>(null);

  readonly loading = signal(true);

  readonly loadError = signal<string | null>(null);

  readonly monthLabel = computed(() => getMonthLabel(this.selectedYear(), this.selectedMonth()));

  readonly hasActivity = computed(() =>
    (this.progress()?.weeks ?? []).some((week) => week.workoutCount > 0),
  );

  ngOnInit(): void {
    this.loadProgress();
  }

  changeMonth(selectedMonth: SelectedMonth): void {
    this.selectedYear.set(selectedMonth.year);

    this.selectedMonth.set(selectedMonth.month);

    this.loadProgress();
  }

  loadProgress(): void {
    this.loading.set(true);
    this.loadError.set(null);

    this.progressService
      .getMonthly(this.selectedYear(), this.selectedMonth())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (progress) => {
          this.progress.set(progress);
        },
        error: (error: unknown) => {
          this.progress.set(null);

          this.loadError.set(
            getApiErrorMessage(error, 'Your monthly progress could not be loaded.'),
          );
        },
      });
  }
}

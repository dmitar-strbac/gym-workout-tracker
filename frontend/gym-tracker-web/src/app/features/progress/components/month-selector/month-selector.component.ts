import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { getMonthLabel } from '../../utils/progress.util';

export interface SelectedMonth {
  year: number;
  month: number;
}

@Component({
  selector: 'app-month-selector',
  templateUrl: './month-selector.component.html',
  styleUrl: './month-selector.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MonthSelectorComponent {
  readonly year = input.required<number>();
  readonly month = input.required<number>();

  readonly monthChanged = output<SelectedMonth>();

  readonly monthLabel = computed(() => getMonthLabel(this.year(), this.month()));

  readonly isCurrentMonth = computed(() => {
    const now = new Date();

    return this.year() === now.getFullYear() && this.month() === now.getMonth() + 1;
  });

  readonly isNextMonthDisabled = computed(() => {
    const now = new Date();

    const selectedMonthIndex = this.year() * 12 + this.month();

    const currentMonthIndex = now.getFullYear() * 12 + (now.getMonth() + 1);

    return selectedMonthIndex >= currentMonthIndex;
  });

  selectPreviousMonth(): void {
    const date = new Date(this.year(), this.month() - 2, 1);

    this.emitDate(date);
  }

  selectNextMonth(): void {
    if (this.isNextMonthDisabled()) {
      return;
    }

    const date = new Date(this.year(), this.month(), 1);

    this.emitDate(date);
  }

  selectCurrentMonth(): void {
    const now = new Date();

    this.monthChanged.emit({
      year: now.getFullYear(),
      month: now.getMonth() + 1,
    });
  }

  private emitDate(date: Date): void {
    this.monthChanged.emit({
      year: date.getFullYear(),
      month: date.getMonth() + 1,
    });
  }
}

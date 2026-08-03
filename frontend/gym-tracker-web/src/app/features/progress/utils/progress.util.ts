import { WeeklyProgress } from '../models/weekly-progress.model';

export interface ProgressSummary {
  totalDurationMinutes: number;
  workoutCount: number;
  averageDifficulty: number | null;
  averageFatigue: number | null;
  activeWeekCount: number;
}

export function calculateProgressSummary(weeks: readonly WeeklyProgress[]): ProgressSummary {
  const totalDurationMinutes = weeks.reduce((total, week) => total + week.totalDurationMinutes, 0);

  const workoutCount = weeks.reduce((total, week) => total + week.workoutCount, 0);

  const activeWeeks = weeks.filter((week) => week.workoutCount > 0);

  return {
    totalDurationMinutes,
    workoutCount,
    averageDifficulty: calculateWeightedAverage(weeks, (week) => week.averageDifficulty),
    averageFatigue: calculateWeightedAverage(weeks, (week) => week.averageFatigue),
    activeWeekCount: activeWeeks.length,
  };
}

export function formatDuration(totalMinutes: number): string {
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;

  if (hours === 0) {
    return `${minutes}m`;
  }

  if (minutes === 0) {
    return `${hours}h`;
  }

  return `${hours}h ${minutes}m`;
}

export function getMonthLabel(year: number, month: number): string {
  return new Intl.DateTimeFormat('en', {
    month: 'long',
    year: 'numeric',
  }).format(new Date(year, month - 1, 1));
}

export function getShortDateLabel(dateValue: string): string {
  return new Intl.DateTimeFormat('en', {
    month: 'short',
    day: 'numeric',
  }).format(parseApiDate(dateValue));
}

export function parseApiDate(dateValue: string): Date {
  const [year, month, day] = dateValue.split('-').map(Number);

  return new Date(year, month - 1, day);
}

function calculateWeightedAverage(
  weeks: readonly WeeklyProgress[],
  selector: (week: WeeklyProgress) => number | null,
): number | null {
  let weightedTotal = 0;
  let totalWorkoutCount = 0;

  for (const week of weeks) {
    const value = selector(week);

    if (value === null || week.workoutCount === 0) {
      continue;
    }

    weightedTotal += value * week.workoutCount;
    totalWorkoutCount += week.workoutCount;
  }

  if (totalWorkoutCount === 0) {
    return null;
  }

  return Math.round((weightedTotal / totalWorkoutCount) * 100) / 100;
}

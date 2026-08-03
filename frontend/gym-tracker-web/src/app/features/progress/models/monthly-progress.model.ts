import { WeeklyProgress } from './weekly-progress.model';

export interface MonthlyProgress {
  year: number;
  month: number;
  weeks: WeeklyProgress[];
}

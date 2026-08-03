export interface WeeklyProgress {
  weekNumber: number;
  startDate: string;
  endDate: string;
  totalDurationMinutes: number;
  workoutCount: number;
  averageDifficulty: number | null;
  averageFatigue: number | null;
}

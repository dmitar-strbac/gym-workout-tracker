import { WorkoutType } from './workout-type.model';

export interface Workout {
  id: string;
  type: WorkoutType;
  durationMinutes: number;
  caloriesBurned: number;
  difficulty: number;
  fatigue: number;
  performedAt: string;
  notes: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

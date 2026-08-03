import { WorkoutType } from './workout-type.model';

export interface WorkoutRequest {
  type: WorkoutType;
  durationMinutes: number;
  caloriesBurned: number;
  difficulty: number;
  fatigue: number;
  performedAt: string;
  notes: string | null;
}

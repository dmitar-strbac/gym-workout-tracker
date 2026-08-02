import { WorkoutType } from './workout-type.model';

export interface WorkoutQuery {
  type?: WorkoutType;
  from?: string;
  to?: string;
}

export type WorkoutPeriod =
  | 'all'
  | 'last7Days'
  | 'last30Days'
  | 'thisMonth';

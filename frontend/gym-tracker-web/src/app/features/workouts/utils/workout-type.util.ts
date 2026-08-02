import { WorkoutType } from '../models/workout-type.model';

export interface WorkoutTypePresentation {
  label: string;
  shortLabel: string;
  description: string;
}

const PRESENTATIONS: Record<
  WorkoutType,
  WorkoutTypePresentation
> = {
  cardio: {
    label: 'Cardio',
    shortLabel: 'Cardio',
    description: 'Endurance and cardiovascular training',
  },
  strengthTraining: {
    label: 'Strength Training',
    shortLabel: 'Strength',
    description: 'Resistance and strength development',
  },
  flexibility: {
    label: 'Flexibility',
    shortLabel: 'Flexibility',
    description: 'Mobility, stretching and recovery',
  },
};

export function getWorkoutTypePresentation(
  type: WorkoutType,
): WorkoutTypePresentation {
  return PRESENTATIONS[type];
}

export function getWorkoutTypeLabel(
  type: WorkoutType,
): string {
  return getWorkoutTypePresentation(type).label;
}

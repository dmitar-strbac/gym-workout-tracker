import { Routes } from '@angular/router';

export const WORKOUT_ROUTES: Routes = [
  {
    path: '',
    title: 'Workouts | GymTracker',
    loadComponent: () =>
      import(
        './pages/workouts-page/workouts-page.component'
      ).then(
        (component) =>
          component.WorkoutsPageComponent,
      ),
  },
];

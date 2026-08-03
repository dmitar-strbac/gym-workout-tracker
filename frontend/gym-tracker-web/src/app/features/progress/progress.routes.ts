import { Routes } from '@angular/router';

export const PROGRESS_ROUTES: Routes = [
  {
    path: '',
    title: 'Progress | GymTracker',
    loadComponent: () =>
      import('./pages/progress-page/progress-page.component').then(
        (component) => component.ProgressPageComponent,
      ),
  },
];

import { Routes } from '@angular/router';
import { authGuard } from './core/auth/guards/auth.guard';
import { AppLayoutComponent } from './core/layout/app-layout/app-layout.component';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then((routes) => routes.AUTH_ROUTES),
  },
  {
    path: '',
    component: AppLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'dashboard',
      },
      {
        path: 'dashboard',
        title: 'Dashboard | GymTracker',
        loadComponent: () =>
          import('./features/dashboard/pages/dashboard-page/dashboard-page.component').then(
            (component) => component.DashboardPageComponent,
          ),
      },
      {
        path: 'workouts',
        loadChildren: () =>
          import('./features/workouts/workout.routes').then((routes) => routes.WORKOUT_ROUTES),
      },
      {
        path: 'progress',
        loadChildren: () =>
          import('./features/progress/progress.routes').then((routes) => routes.PROGRESS_ROUTES),
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];

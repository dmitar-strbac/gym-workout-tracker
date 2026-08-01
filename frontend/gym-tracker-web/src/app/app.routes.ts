import { Routes } from '@angular/router';
import { authGuard } from './core/auth/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'dashboard',
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then(
        (routes) => routes.AUTH_ROUTES,
      ),
  },
  {
    path: 'dashboard',
    title: 'Dashboard | GymTracker',
    canActivate: [authGuard],
    loadComponent: () =>
      import(
        './features/dashboard/dashboard-placeholder.component'
      ).then(
        (component) =>
          component.DashboardPlaceholderComponent,
      ),
  },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];

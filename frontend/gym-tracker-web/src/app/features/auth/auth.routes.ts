import { Routes } from '@angular/router';
import { guestGuard } from '../../core/auth/guards/guest.guard';
import { AuthLayoutComponent } from './layout/auth-layout.component';

export const AUTH_ROUTES: Routes = [
  {
    path: '',
    component: AuthLayoutComponent,
    canActivate: [guestGuard],
    children: [
      {
        path: 'login',
        title: 'Sign In | GymTracker',
        loadComponent: () =>
          import('./login/login.component').then(
            (component) => component.LoginComponent,
          ),
      },
      {
        path: 'register',
        title: 'Create Account | GymTracker',
        loadComponent: () =>
          import('./register/register.component').then(
            (component) => component.RegisterComponent,
          ),
      },
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'login',
      },
    ],
  },
];

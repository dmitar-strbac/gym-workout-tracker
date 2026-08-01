import {
  HttpErrorResponse,
  HttpInterceptorFn,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

const ANONYMOUS_AUTH_ENDPOINTS = [
  '/api/auth/login',
  '/api/auth/register',
];

export const authInterceptor: HttpInterceptorFn = (
  request,
  next,
) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const accessToken = authService.getAccessToken();

  const authenticatedRequest = accessToken
    ? request.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`,
        },
      })
    : request;

  return next(authenticatedRequest).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        accessToken &&
        !isAnonymousAuthRequest(request.url)
      ) {
        authService.clearSession();

        void router.navigate(['/auth/login'], {
          queryParams: {
            sessionExpired: true,
          },
        });
      }

      return throwError(() => error);
    }),
  );
};

function isAnonymousAuthRequest(url: string): boolean {
  return ANONYMOUS_AUTH_ENDPOINTS.some(
    (endpoint) => url.includes(endpoint),
  );
}

import { HttpClient } from '@angular/common/http';
import {
  computed,
  inject,
  Injectable,
  signal,
} from '@angular/core';
import {
  catchError,
  Observable,
  of,
  tap,
} from 'rxjs';
import { LoginRequest } from '../../../features/auth/models/login-request.model';
import { RegisterRequest } from '../../../features/auth/models/register-request.model';
import { AuthenticationResponse } from '../models/authentication-response.model';
import { User } from '../models/user.model';
import { TokenStorageService } from './token-storage.service';

const AUTH_API_URL = '/api/auth';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenStorage = inject(TokenStorageService);

  private readonly currentUserState = signal<User | null>(null);

  readonly currentUser = this.currentUserState.asReadonly();

  readonly isAuthenticated = computed(
    () => this.currentUserState() !== null,
  );

  readonly displayName = computed(() => {
    const user = this.currentUserState();

    return user
      ? `${user.firstName} ${user.lastName}`
      : '';
  });

  login(
    request: LoginRequest,
  ): Observable<AuthenticationResponse> {
    return this.http
      .post<AuthenticationResponse>(
        `${AUTH_API_URL}/login`,
        request,
      )
      .pipe(
        tap((response) => this.establishSession(response)),
      );
  }

  register(
    request: RegisterRequest,
  ): Observable<AuthenticationResponse> {
    return this.http
      .post<AuthenticationResponse>(
        `${AUTH_API_URL}/register`,
        request,
      )
      .pipe(
        tap((response) => this.establishSession(response)),
      );
  }

  restoreSession(): Observable<User | null> {
    if (!this.tokenStorage.hasValidSession()) {
      this.clearSession();
      return of(null);
    }

    return this.http
      .get<User>(`${AUTH_API_URL}/me`)
      .pipe(
        tap((user) => this.currentUserState.set(user)),
        catchError(() => {
          this.clearSession();
          return of(null);
        }),
      );
  }

  clearSession(): void {
    this.tokenStorage.clearSession();
    this.currentUserState.set(null);
  }

  getAccessToken(): string | null {
    return this.tokenStorage.getAccessToken();
  }

  hasStoredValidSession(): boolean {
    return this.tokenStorage.hasValidSession();
  }

  private establishSession(
    response: AuthenticationResponse,
  ): void {
    this.tokenStorage.saveSession(response);
    this.currentUserState.set(response.user);
  }
}

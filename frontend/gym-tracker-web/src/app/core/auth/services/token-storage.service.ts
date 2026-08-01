import { isPlatformBrowser } from '@angular/common';
import { inject, Injectable, PLATFORM_ID } from '@angular/core';
import { AuthenticationResponse } from '../models/authentication-response.model';

const ACCESS_TOKEN_KEY = 'gymTracker.accessToken';
const EXPIRES_AT_KEY = 'gymTracker.expiresAtUtc';

@Injectable({
  providedIn: 'root',
})
export class TokenStorageService {
  private readonly platformId = inject(PLATFORM_ID);

  getAccessToken(): string | null {
    if (!this.isBrowser()) {
      return null;
    }

    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  saveSession(response: AuthenticationResponse): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.setItem(
      ACCESS_TOKEN_KEY,
      response.accessToken,
    );

    localStorage.setItem(
      EXPIRES_AT_KEY,
      response.expiresAtUtc,
    );
  }

  clearSession(): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(EXPIRES_AT_KEY);
  }

  hasValidSession(): boolean {
    const token = this.getAccessToken();
    const expiresAtUtc = this.getExpiration();

    if (!token || !expiresAtUtc) {
      return false;
    }

    return expiresAtUtc.getTime() > Date.now();
  }

  private getExpiration(): Date | null {
    if (!this.isBrowser()) {
      return null;
    }

    const storedValue = localStorage.getItem(EXPIRES_AT_KEY);

    if (!storedValue) {
      return null;
    }

    const parsedDate = new Date(storedValue);

    if (Number.isNaN(parsedDate.getTime())) {
      return null;
    }

    return parsedDate;
  }

  private isBrowser(): boolean {
    return isPlatformBrowser(this.platformId);
  }
}

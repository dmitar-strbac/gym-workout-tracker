import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
} from '@angular/router';
import { ToastContainerComponent } from '../../../shared/components/toast-container/toast-container.component';
import { AuthService } from '../../auth/services/auth.service';

@Component({
  selector: 'app-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    ToastContainerComponent,
  ],
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppLayoutComponent {
  private readonly router = inject(Router);

  readonly authService = inject(AuthService);
  readonly mobileNavigationOpen = signal(false);

  toggleMobileNavigation(): void {
    this.mobileNavigationOpen.update((open) => !open);
  }

  closeMobileNavigation(): void {
    this.mobileNavigationOpen.set(false);
  }

  logout(): void {
    this.authService.clearSession();

    void this.router.navigate(['/auth/login']);
  }
}

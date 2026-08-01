import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import {
  ActivatedRoute,
  Router,
  RouterLink,
} from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/auth/services/auth.service';
import { getApiErrorMessage } from '../../../core/http/api-error.util';
import { LoginRequest } from '../models/login-request.model';

interface LoginForm {
  email: FormControl<string>;
  password: FormControl<string>;
  rememberMe: FormControl<boolean>;
}

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isSubmitting = signal(false);
  readonly serverError = signal<string | null>(null);
  readonly passwordVisible = signal(false);

  readonly sessionExpired =
    this.route.snapshot.queryParamMap.get(
      'sessionExpired',
    ) === 'true';

  readonly form = new FormGroup<LoginForm>({
    email: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.email,
        Validators.maxLength(256),
      ],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(100),
      ],
    }),
    rememberMe: new FormControl(true, {
      nonNullable: true,
    }),
  });

  get emailControl(): FormControl<string> {
    return this.form.controls.email;
  }

  get passwordControl(): FormControl<string> {
    return this.form.controls.password;
  }

  togglePasswordVisibility(): void {
    this.passwordVisible.update(
      (isVisible) => !isVisible,
    );
  }

  submit(): void {
    this.serverError.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const formValue = this.form.getRawValue();

    const request: LoginRequest = {
      email: formValue.email.trim(),
      password: formValue.password,
    };

    this.authService
      .login(request)
      .pipe(
        finalize(() => this.isSubmitting.set(false)),
      )
      .subscribe({
        next: () => {
          const returnUrl =
            this.getSafeReturnUrl();

          void this.router.navigateByUrl(returnUrl);
        },
        error: (error: unknown) => {
          this.serverError.set(
            getApiErrorMessage(
              error,
              'Unable to sign in. Please check your details and try again.',
            ),
          );
        },
      });
  }

  private getSafeReturnUrl(): string {
    const returnUrl =
      this.route.snapshot.queryParamMap.get(
        'returnUrl',
      );

    if (
      !returnUrl ||
      !returnUrl.startsWith('/') ||
      returnUrl.startsWith('//')
    ) {
      return '/dashboard';
    }

    return returnUrl;
  }
}

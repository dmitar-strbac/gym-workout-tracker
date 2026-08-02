import {
  Injectable,
  signal,
} from '@angular/core';

export type ToastType = 'success' | 'error';

export interface ToastMessage {
  id: number;
  type: ToastType;
  title: string;
  message: string;
}

@Injectable({
  providedIn: 'root',
})
export class ToastService {
  private readonly toastState =
    signal<ToastMessage[]>([]);

  private nextId = 1;

  readonly toasts = this.toastState.asReadonly();

  success(title: string, message: string): void {
    this.show('success', title, message);
  }

  error(title: string, message: string): void {
    this.show('error', title, message);
  }

  dismiss(id: number): void {
    this.toastState.update((toasts) =>
      toasts.filter((toast) => toast.id !== id),
    );
  }

  private show(
    type: ToastType,
    title: string,
    message: string,
  ): void {
    const toast: ToastMessage = {
      id: this.nextId,
      type,
      title,
      message,
    };

    this.nextId += 1;

    this.toastState.update((toasts) => [
      ...toasts,
      toast,
    ]);

    window.setTimeout(() => {
      this.dismiss(toast.id);
    }, 4500);
  }
}

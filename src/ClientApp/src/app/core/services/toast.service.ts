import {Injectable, inject} from '@angular/core';
import {MatSnackBar} from '@angular/material/snack-bar';

export type ToastKind = 'success' | 'error' | 'info' | 'warning';

/**
 * App-wide toasts on top of Material's snack bar (replaces ngx-toast, which has no Angular 22 release).
 * The method names match the old service so call sites stay readable.
 */
@Injectable({providedIn: 'root'})
export class ToastService {
  private readonly snackBar = inject(MatSnackBar);

  success(message: string, title?: string): void {
    this.show('success', message, title);
  }

  error(message: string, title?: string): void {
    this.show('error', message, title, 6000);
  }

  info(message: string, title?: string): void {
    this.show('info', message, title);
  }

  warning(message: string, title?: string): void {
    this.show('warning', message, title);
  }

  private show(kind: ToastKind, message: string, title?: string, duration = 4000): void {
    this.snackBar.open(title ? `${title}: ${message}` : message, 'Close', {
      duration,
      horizontalPosition: 'end',
      verticalPosition: 'bottom',
      panelClass: ['app-toast', `app-toast--${kind}`],
      politeness: kind === 'error' ? 'assertive' : 'polite'
    });
  }
}

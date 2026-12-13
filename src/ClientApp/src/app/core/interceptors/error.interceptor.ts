import {Injectable} from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import {catchError, Observable, throwError} from 'rxjs';
import {ToastService} from '../services/toast.service';
import {ApiError} from '../../shared/models/problem-details';

const FALLBACK_MESSAGES: Record<number, string> = {
  0: 'The server is unreachable. Check your connection and try again.',
  401: 'Please sign in to continue.',
  403: 'You do not have permission to do this.',
  404: 'The requested resource was not found.',
  429: 'Too many requests. Please wait a moment and try again.',
  500: 'Something went wrong on our side. Please try again later.'
};

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {

  constructor(private toast: ToastService) {
  }

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(
      catchError((response: HttpErrorResponse) => {
        const fallback = FALLBACK_MESSAGES[response.status]
          ?? (response.status >= 500 ? FALLBACK_MESSAGES[500] : 'The request could not be completed.');
        const error = ApiError.fromResponse(response.status, response.error, fallback);

        // Validation errors belong next to the form fields, so the component shows them.
        if (!error.isValidation) {
          this.toast.error(error.message, error.status === 0 ? 'Network error' : `Error ${error.status}`);
        }

        return throwError(() => error);
      })
    );
  }
}

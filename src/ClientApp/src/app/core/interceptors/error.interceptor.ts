import {HttpErrorResponse, HttpInterceptorFn} from '@angular/common/http';
import {inject} from '@angular/core';
import {catchError, throwError} from 'rxjs';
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

/** Turns every failed HTTP call into an {@link ApiError} and shows non-validation errors as a toast. */
export const errorInterceptor: HttpInterceptorFn = (request, next) => {
  const toast = inject(ToastService);

  return next(request).pipe(
    catchError((response: HttpErrorResponse) => {
      const fallback = FALLBACK_MESSAGES[response.status]
        ?? (response.status >= 500 ? FALLBACK_MESSAGES[500] : 'The request could not be completed.');
      const error = ApiError.fromResponse(response.status, response.error, fallback);

      // Validation errors belong next to the form fields, so the component shows them.
      if (!error.isValidation) {
        toast.error(error.message, error.status === 0 ? 'Network error' : `Error ${error.status}`);
      }

      return throwError(() => error);
    })
  );
};

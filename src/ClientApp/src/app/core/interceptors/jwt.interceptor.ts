import {HttpInterceptorFn} from '@angular/common/http';
import {inject} from '@angular/core';
import {AccountService} from '../../account/account.service';
import {environment} from '../../../environments/environment';

/**
 * Adds the bearer token to requests for our own API only. Third-party hosts (Cloudinary images,
 * Stripe, fonts) must never receive the user's access token.
 */
export const jwtInterceptor: HttpInterceptorFn = (request, next) => {
  const token = inject(AccountService).currentUser()?.token;
  if (!token || !isApiRequest(request.url)) {
    return next(request);
  }

  return next(request.clone({setHeaders: {Authorization: `Bearer ${token}`}}));
};

function isApiRequest(url: string): boolean {
  const apiUrl = new URL(environment.apiUrl, window.location.origin);
  const requestUrl = new URL(url, window.location.origin);
  return requestUrl.origin === apiUrl.origin && requestUrl.pathname.startsWith(apiUrl.pathname);
}

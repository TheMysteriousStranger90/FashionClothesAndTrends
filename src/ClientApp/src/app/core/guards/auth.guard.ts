import {inject} from '@angular/core';
import {CanActivateFn, Router} from '@angular/router';
import {AccountService} from '../../account/account.service';

/** Sends anonymous visitors to the sign-in page and brings them back afterwards. */
export const authGuard: CanActivateFn = (_route, state) => {
  if (inject(AccountService).isAuthenticated()) {
    return true;
  }

  return inject(Router).createUrlTree(['/account/login'], {queryParams: {returnUrl: state.url}});
};
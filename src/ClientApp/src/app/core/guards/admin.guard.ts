import {inject} from '@angular/core';
import {CanActivateFn, Router} from '@angular/router';
import {AccountService} from '../../account/account.service';
import {ToastService} from '../services/toast.service';

/** Lets administrators through; everyone else lands on the shop with a short explanation. */
export const adminGuard: CanActivateFn = () => {
  if (inject(AccountService).isAdmin()) {
    return true;
  }

  inject(ToastService).warning('This area is for administrators only.');
  return inject(Router).createUrlTree(['/shop']);
};
import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import {ToastService} from '../services/toast.service';
import { map } from 'rxjs';
import { AccountService } from '../../account/account.service';

export const adminGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const toast = inject(ToastService);

  return accountService.currentUser$.pipe(
    map(user => {
      if (!user) return false;
      if (user.roles.includes('Administrator')) {
        return true;
      } else {
        toast.error('You cannot enter');
        return false;
      }
    })
  )
};

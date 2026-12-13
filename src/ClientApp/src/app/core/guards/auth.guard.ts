import {inject} from '@angular/core';
import {CanActivateFn, Router} from '@angular/router';
import {ToastService} from '../services/toast.service';
import {map} from 'rxjs';
import {AccountService} from '../../account/account.service';

export const authGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const toast = inject(ToastService);
  const router = inject(Router);

  return accountService.currentUser$.pipe(
    map(user => {
      if (user) {
        return true;
      } else {
        toast.error('You shall not pass!');
        router.navigate(['/account/login'], { queryParams: { returnUrl: state.url } });
        return false;
      }
    })
  );
};

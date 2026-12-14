import {TestBed} from '@angular/core/testing';
import {signal} from '@angular/core';
import {ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree} from '@angular/router';
import {testProviders} from '../../../testing/test-providers';
import {AccountService} from '../../account/account.service';
import {ToastService} from '../services/toast.service';
import {adminGuard} from './admin.guard';

describe('adminGuard', () => {
  const toast = {warning: vi.fn()};

  function run(isAdmin: boolean) {
    toast.warning.mockReset();
    TestBed.configureTestingModule({
      providers: [
        ...testProviders,
        {provide: AccountService, useValue: {isAdmin: signal(isAdmin)}},
        {provide: ToastService, useValue: toast}
      ]
    });
    return TestBed.runInInjectionContext(() =>
      adminGuard({} as ActivatedRouteSnapshot, {url: '/admin'} as RouterStateSnapshot));
  }

  it('lets an administrator through', () => {
    expect(run(true)).toBe(true);
    expect(toast.warning).not.toHaveBeenCalled();
  });

  it('redirects everyone else to the shop with a notice', () => {
    expect((run(false) as UrlTree).toString()).toBe('/shop');
    expect(toast.warning).toHaveBeenCalledOnce();
  });
});
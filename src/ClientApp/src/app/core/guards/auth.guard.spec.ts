import {TestBed} from '@angular/core/testing';
import {signal} from '@angular/core';
import {ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree} from '@angular/router';
import {testProviders} from '../../../testing/test-providers';
import {AccountService} from '../../account/account.service';
import {authGuard} from './auth.guard';

describe('authGuard', () => {
  function run(isAuthenticated: boolean, url = '/orders') {
    TestBed.configureTestingModule({
      providers: [...testProviders, {provide: AccountService, useValue: {isAuthenticated: signal(isAuthenticated)}}]
    });
    return TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, {url} as RouterStateSnapshot));
  }

  it('lets a signed-in user through', () => {
    expect(run(true)).toBe(true);
  });

  it('sends an anonymous visitor to sign in and remembers where they were going', () => {
    const result = run(false, '/orders/42') as UrlTree;

    expect(result.toString()).toBe('/account/login?returnUrl=%2Forders%2F42');
  });
});
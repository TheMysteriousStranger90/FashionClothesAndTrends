import {TestBed} from '@angular/core/testing';
import {HttpTestingController} from '@angular/common/http/testing';
import {provideRouter} from '@angular/router';
import {environment} from '../../environments/environment';
import {testProviders} from '../../testing/test-providers';
import {NotificationsService} from '../notifications/notifications.service';
import {AccountService} from './account.service';

describe('AccountService', () => {
  const jobsSession = environment.apiUrl + 'admin/jobs-session';
  let backend: HttpTestingController;

  afterEach(() => {
    backend.verify();
    localStorage.clear();
  });

  it('ends the jobs dashboard session when an administrator signs out', () => {
    const service = signedInAs('Administrator');

    service.logout();

    const request = backend.expectOne({method: 'DELETE', url: jobsSession});
    expect(request.request.withCredentials).toBe(true);
    expect(service.currentUser()).toBeNull();
  });

  it('does not call the admin API when a buyer signs out', () => {
    const service = signedInAs('Buyer');

    service.logout();

    backend.expectNone(jobsSession);
    expect(service.currentUser()).toBeNull();
  });

  function signedInAs(role: string): AccountService {
    const token = `header.${btoa(JSON.stringify({role}))}.signature`;
    localStorage.setItem('user', JSON.stringify({id: 'user-1', token}));
    TestBed.configureTestingModule({
      providers: [
        ...testProviders,
        // Signing out returns to the shop.
        provideRouter([{path: 'shop', children: []}]),
        {provide: NotificationsService, useValue: {startConnection: vi.fn(), stopConnection: vi.fn()}}
      ]
    });
    backend = TestBed.inject(HttpTestingController);
    return TestBed.inject(AccountService);
  }
});

import {TestBed} from '@angular/core/testing';
import {signal} from '@angular/core';
import {HttpClient, provideHttpClient, withInterceptors} from '@angular/common/http';
import {HttpTestingController, provideHttpClientTesting} from '@angular/common/http/testing';
import {AccountService} from '../../account/account.service';
import {environment} from '../../../environments/environment';
import {jwtInterceptor} from './jwt.interceptor';

describe('jwtInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const currentUser = signal<{token: string} | null>({token: 'secret-token'});

  beforeEach(() => {
    currentUser.set({token: 'secret-token'});
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([jwtInterceptor])),
        provideHttpClientTesting(),
        {provide: AccountService, useValue: {currentUser}}
      ]
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  function authorizationFor(url: string): string | null {
    http.get(url).subscribe();
    const request = backend.expectOne(url);
    request.flush({});
    return request.request.headers.get('Authorization');
  }

  it('adds the bearer token to API requests', () => {
    expect(authorizationFor(environment.apiUrl + 'orders')).toBe('Bearer secret-token');
  });

  it('never sends the token to third-party hosts', () => {
    expect(authorizationFor('https://res.cloudinary.com/demo/image.jpg')).toBeNull();
  });

  it('sends no header when nobody is signed in', () => {
    currentUser.set(null);

    expect(authorizationFor(environment.apiUrl + 'clothing')).toBeNull();
  });
});
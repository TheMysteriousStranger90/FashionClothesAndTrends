import {DOCUMENT} from '@angular/core';
import {TestBed} from '@angular/core/testing';
import {HttpTestingController} from '@angular/common/http/testing';
import {environment} from '../../environments/environment';
import {testProviders} from '../../testing/test-providers';
import {AdminService} from './admin.service';

describe('AdminService', () => {
  const assign = vi.fn();
  let service: AdminService;
  let backend: HttpTestingController;

  beforeEach(() => {
    assign.mockReset();
    TestBed.configureTestingModule({
      providers: [...testProviders, {provide: DOCUMENT, useValue: {location: {assign}}}]
    });
    service = TestBed.inject(AdminService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('opens the jobs dashboard only after the API has set the session cookie', () => {
    service.openJobsDashboard().subscribe();

    const request = backend.expectOne({method: 'POST', url: environment.apiUrl + 'admin/jobs-session'});
    expect(request.request.withCredentials).toBe(true);
    expect(assign).not.toHaveBeenCalled();

    request.flush(null, {status: 204, statusText: 'No Content'});
    expect(assign).toHaveBeenCalledExactlyOnceWith(environment.jobsUrl);
  });

  it('stays on the page when the API refuses the session', () => {
    service.openJobsDashboard().subscribe({error: () => undefined});

    backend.expectOne(environment.apiUrl + 'admin/jobs-session').flush(null, {status: 403, statusText: 'Forbidden'});

    expect(assign).not.toHaveBeenCalled();
  });
});

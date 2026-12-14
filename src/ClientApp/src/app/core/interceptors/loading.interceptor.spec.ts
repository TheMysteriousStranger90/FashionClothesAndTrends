import {TestBed} from '@angular/core/testing';
import {HttpClient, provideHttpClient, withInterceptors} from '@angular/common/http';
import {HttpTestingController, provideHttpClientTesting} from '@angular/common/http/testing';
import {BusyService} from '../services/busy.service';
import {loadingInterceptor} from './loading.interceptor';

describe('loadingInterceptor', () => {
  const busy = {busy: vi.fn(), idle: vi.fn()};

  beforeEach(() => {
    busy.busy.mockReset();
    busy.idle.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([loadingInterceptor])),
        provideHttpClientTesting(),
        {provide: BusyService, useValue: busy}
      ]
    });
  });

  it('marks the app busy for the lifetime of a request, also when it fails', () => {
    const http = TestBed.inject(HttpClient);
    const backend = TestBed.inject(HttpTestingController);

    http.get('/api/test').subscribe({error: () => undefined});
    expect(busy.busy).toHaveBeenCalledOnce();
    expect(busy.idle).not.toHaveBeenCalled();

    backend.expectOne('/api/test').flush(null, {status: 500, statusText: 'Error'});
    expect(busy.idle).toHaveBeenCalledOnce();
  });
});
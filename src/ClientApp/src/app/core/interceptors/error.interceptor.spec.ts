import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';
import { ApiError } from '../../shared/models/problem-details';
import { ToastService } from '../services/toast.service';
import { errorInterceptor } from './error.interceptor';

describe('errorInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const toast = { error: vi.fn(), success: vi.fn(), info: vi.fn(), warning: vi.fn() };

  beforeEach(() => {
    toast.error.mockReset();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        { provide: ToastService, useValue: toast }
      ]
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  async function failWith(status: number, body: object): Promise<ApiError> {
    const request = firstValueFrom(http.get('/api/test'));
    backend.expectOne('/api/test').flush(body, { status, statusText: 'Error' });
    return request.then(() => { throw new Error('expected the request to fail'); }, e => e as ApiError);
  }

  it('passes validation errors to the form without a toast', async () => {
    const error = await failWith(400, { status: 400, code: 'validation-failed', errors: { Email: ['Required'] } });

    expect(error).toBeInstanceOf(ApiError);
    expect(error.fieldErrors['Email']).toEqual(['Required']);
    expect(toast.error).not.toHaveBeenCalled();
  });

  it('shows the server detail for other errors', async () => {
    const error = await failWith(409, { status: 409, code: 'orders.already-paid', detail: 'This order has already been paid.' });

    expect(error.code).toBe('orders.already-paid');
    expect(toast.error).toHaveBeenCalledWith('This order has already been paid.', 'Error 409');
  });

  it('uses a friendly message when a 500 has no detail', async () => {
    await failWith(500, { status: 500, code: 'server-error' });

    expect(toast.error).toHaveBeenCalledWith('Something went wrong on our side. Please try again later.', 'Error 500');
  });
});

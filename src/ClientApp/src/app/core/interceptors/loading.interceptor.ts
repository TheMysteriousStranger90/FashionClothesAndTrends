import {HttpInterceptorFn} from '@angular/common/http';
import {inject} from '@angular/core';
import {finalize} from 'rxjs';
import {BusyService} from '../services/busy.service';

/** Counts requests in flight so the app can show one global loading indicator. */
export const loadingInterceptor: HttpInterceptorFn = (request, next) => {
  const busyService = inject(BusyService);
  busyService.busy();

  return next(request).pipe(finalize(() => busyService.idle()));
};

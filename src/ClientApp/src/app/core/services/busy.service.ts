import {Injectable, computed, signal} from '@angular/core';

/** Counts HTTP requests in flight; the shell shows a thin progress bar while any are running. */
@Injectable({providedIn: 'root'})
export class BusyService {
  private readonly requestCount = signal(0);

  readonly isBusy = computed(() => this.requestCount() > 0);

  busy(): void {
    this.requestCount.update(count => count + 1);
  }

  idle(): void {
    this.requestCount.update(count => Math.max(0, count - 1));
  }
}

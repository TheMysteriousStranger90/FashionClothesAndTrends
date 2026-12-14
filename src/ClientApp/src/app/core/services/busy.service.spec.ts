import {TestBed} from '@angular/core/testing';
import {BusyService} from './busy.service';

describe('BusyService', () => {
  it('stays busy until every request has finished', () => {
    const service = TestBed.inject(BusyService);

    service.busy();
    service.busy();
    service.idle();
    expect(service.isBusy()).toBe(true);

    service.idle();
    expect(service.isBusy()).toBe(false);
  });

  it('never counts below zero', () => {
    const service = TestBed.inject(BusyService);

    service.idle();
    service.busy();

    expect(service.isBusy()).toBe(true);
  });
});
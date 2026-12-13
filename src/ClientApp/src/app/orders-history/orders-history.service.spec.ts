import { testProviders } from '../../testing/test-providers';
import { TestBed } from '@angular/core/testing';

import { OrdersHistoryService } from './orders-history.service';

describe('OrdersHistoryService', () => {
  let service: OrdersHistoryService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders]
    });
    service = TestBed.inject(OrdersHistoryService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

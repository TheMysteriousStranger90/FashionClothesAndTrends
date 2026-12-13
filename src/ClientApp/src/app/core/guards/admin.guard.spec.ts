import { testProviders } from '../../../testing/test-providers';
import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { adminGuard } from './admin.guard';

describe('adminGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) => 
      TestBed.runInInjectionContext(() => adminGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders]
    });
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});

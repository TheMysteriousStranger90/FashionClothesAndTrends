import { testProviders } from '../../../testing/test-providers';
import { TestBed } from '@angular/core/testing';
import { ResolveFn } from '@angular/router';
import { User } from '../../shared/models/user';

import { userDetailedResolver } from './user-detailed.resolver';

describe('userDetailedResolver', () => {
  const executeResolver: ResolveFn<User> = (...resolverParameters) => 
      TestBed.runInInjectionContext(() => userDetailedResolver(...resolverParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders]
    });
  });

  it('should be created', () => {
    expect(executeResolver).toBeTruthy();
  });
});

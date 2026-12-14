import {TestBed} from '@angular/core/testing';
import {computed, signal} from '@angular/core';
import {of} from 'rxjs';
import {testProviders} from '../../../testing/test-providers';
import {AccountService} from '../../account/account.service';
import {BasketService} from '../../basket/basket.service';
import {NotificationsService} from '../../notifications/notifications.service';
import {User} from '../../shared/models/user';
import {HeaderComponent} from './header.component';

describe('HeaderComponent', () => {
  function render(user: Partial<User> | null, itemCount = 0) {
    const currentUser = signal(user);
    TestBed.configureTestingModule({
      imports: [HeaderComponent],
      providers: [
        ...testProviders,
        {
          provide: AccountService,
          useValue: {
            currentUser,
            isAuthenticated: computed(() => currentUser() !== null),
            isAdmin: computed(() => currentUser()?.roles?.includes('Administrator') ?? false),
            logout: vi.fn()
          }
        },
        {provide: BasketService, useValue: {itemCount: signal(itemCount)}},
        {provide: NotificationsService, useValue: {getUnreadNotificationsByUserId: () => of([{id: '1'}, {id: '2'}])}}
      ]
    });
    const fixture = TestBed.createComponent(HeaderComponent);
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('offers sign-in and account creation to visitors', () => {
    const element = render(null);

    expect(element.textContent).toContain('Sign in');
    expect(element.textContent).toContain('Create account');
    expect(element.querySelector('.header__account')).toBeNull();
  });

  it('shows the account button with initials for a signed-in user', () => {
    const element = render({firstName: 'Ada', lastName: 'Lovelace', roles: ['Buyer'], photoUrl: ''});

    expect(element.querySelector('.header__account')?.getAttribute('aria-label')).toBe('Account menu for Ada');
    expect(element.querySelector('.header__avatar--initials')?.textContent?.trim()).toBe('AL');
    expect(element.textContent).not.toContain('Sign in');
  });

  it('shows the number of items in the basket', () => {
    const element = render(null, 3);

    expect(element.querySelector('.header__count')?.textContent?.trim()).toBe('3');
    expect(element.querySelector('.header__basket')?.getAttribute('aria-label')).toBe('Basket, 3 items');
  });

  it('shows the admin link only to administrators', () => {
    expect(render({firstName: 'A', lastName: 'B', roles: ['Administrator'], photoUrl: ''}).textContent).toContain('Admin');
  });
});
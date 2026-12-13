import { NO_ERRORS_SCHEMA } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { testProviders } from '../testing/test-providers';
import { AccountService } from './account/account.service';
import { BasketService } from './basket/basket.service';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(() => TestBed.configureTestingModule({
    providers: [...testProviders],
    schemas: [NO_ERRORS_SCHEMA],
    declarations: [AppComponent]
  }));

  it('creates the app shell', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('restores the signed-in user and the basket on start', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const account = TestBed.inject(AccountService);
    const basket = TestBed.inject(BasketService);
    const loadUser = vi.spyOn(account, 'loadCurrentUser');
    const loadBasket = vi.spyOn(basket, 'loadFromStorage');

    fixture.detectChanges();

    expect(loadUser).toHaveBeenCalledOnce();
    expect(loadBasket).toHaveBeenCalledOnce();
  });
});
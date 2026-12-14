import { NO_ERRORS_SCHEMA } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { testProviders } from '../testing/test-providers';
import { AccountService } from './account/account.service';
import { BasketService } from './basket/basket.service';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(() => TestBed.configureTestingModule({
    imports: [AppComponent],
    providers: [...testProviders],
    schemas: [NO_ERRORS_SCHEMA]
}));

  it('creates the app shell', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('restores the signed-in user and the basket on start', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const account = TestBed.inject(AccountService);
    const basket = TestBed.inject(BasketService);
    const loadUser = vi.spyOn(account, 'connectRealtime');
    const loadBasket = vi.spyOn(basket, 'loadFromStorage');

    fixture.detectChanges();

    expect(loadUser).toHaveBeenCalledOnce();
    expect(loadBasket).toHaveBeenCalledOnce();
  });
});
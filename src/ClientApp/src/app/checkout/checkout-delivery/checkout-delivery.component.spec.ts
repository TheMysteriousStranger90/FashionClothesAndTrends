import { NO_ERRORS_SCHEMA } from '@angular/core';
import { testProviders } from '../../../testing/test-providers';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutDeliveryComponent } from './checkout-delivery.component';

describe('CheckoutDeliveryComponent', () => {
  let component: CheckoutDeliveryComponent;
  let fixture: ComponentFixture<CheckoutDeliveryComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders],
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [CheckoutDeliveryComponent]
    });
    fixture = TestBed.createComponent(CheckoutDeliveryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

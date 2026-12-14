import {TestBed} from '@angular/core/testing';
import {FormBuilder} from '@angular/forms';
import {CdkStepper} from '@angular/cdk/stepper';
import {testProviders} from '../../../testing/test-providers';
import {createCheckoutForm} from '../checkout-form';
import {CheckoutPaymentComponent} from './checkout-payment.component';

describe('CheckoutPaymentComponent', () => {
  it('renders inside the checkout form', () => {
    TestBed.configureTestingModule({
      imports: [CheckoutPaymentComponent],
      // Step buttons (matStepperNext/Previous) need the parent stepper.
      providers: [...testProviders, {provide: CdkStepper, useValue: {next: () => undefined, previous: () => undefined}}]
    });
    const fixture = TestBed.createComponent(CheckoutPaymentComponent);
    fixture.componentRef.setInput('checkoutForm', createCheckoutForm(TestBed.inject(FormBuilder)));

    fixture.detectChanges();

    expect(fixture.componentInstance).toBeTruthy();
  });
});
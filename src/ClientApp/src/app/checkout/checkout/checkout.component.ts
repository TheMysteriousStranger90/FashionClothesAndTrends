import {createCheckoutForm} from '../checkout-form';
import { Component, OnInit, ChangeDetectionStrategy, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {AccountService} from '../../account/account.service';
import {BasketService} from '../../basket/basket.service';
import {UsersService} from '../../users/users.service';
import { MatStepper, MatStep, MatStepLabel, MatStepperPrevious } from '@angular/material/stepper';
import { CheckoutAddressComponent } from '../checkout-address/checkout-address.component';
import { CheckoutDeliveryComponent } from '../checkout-delivery/checkout-delivery.component';
import { MatButton } from '@angular/material/button';
import { CheckoutReviewComponent } from '../checkout-review/checkout-review.component';
import { CheckoutPaymentComponent } from '../checkout-payment/checkout-payment.component';
import { OrderTotalsComponent } from '../../shared/order-totals/order-totals.component';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout',
    templateUrl: './checkout.component.html',
    styleUrls: ['./checkout.component.sass'],
    imports: [MatStepper, MatStep, ReactiveFormsModule, MatStepLabel, CheckoutAddressComponent, CheckoutDeliveryComponent, MatButton, MatStepperPrevious, CheckoutReviewComponent, CheckoutPaymentComponent, OrderTotalsComponent]
})
export class CheckoutComponent implements OnInit {
  private fb = inject(FormBuilder);
  private accountService = inject(AccountService);
  private usersService = inject(UsersService);
  private basketService = inject(BasketService);


  ngOnInit(): void {
    this.getAddressFormValues();
    this.getDeliveryMethodValue();
  }

  checkoutForm = createCheckoutForm(this.fb);

  getAddressFormValues() {
    this.usersService.getUserAddress().subscribe({
      next: address => {
        address && this.checkoutForm.get('addressForm')?.patchValue(address);
      }
    });
  }

  getDeliveryMethodValue() {
    const basket = this.basketService.getCurrentBasketValue();
    if (basket && basket.deliveryMethodId) {
      this.checkoutForm.get('deliveryForm')?.get('deliveryMethod')?.patchValue(basket.deliveryMethodId.toString());
    }
  }

  get addressForm(): FormGroup {
    return this.checkoutForm.get('addressForm') as FormGroup;
  }

  get deliveryForm(): FormGroup {
    return this.checkoutForm.get('deliveryForm') as FormGroup;
  }

  get paymentForm(): FormGroup {
    return this.checkoutForm.get('paymentForm') as FormGroup;
  }
}

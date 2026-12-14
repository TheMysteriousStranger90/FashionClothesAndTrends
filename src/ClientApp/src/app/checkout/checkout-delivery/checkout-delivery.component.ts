import {Component, ChangeDetectionStrategy, inject, input} from '@angular/core';
import {toSignal} from '@angular/core/rxjs-interop';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import {DeliveryMethod} from '../../shared/models/delivery-method';
import {CheckoutService} from '../checkout.service';
import {BasketService} from '../../basket/basket.service';
import { CurrencyPipe } from '@angular/common';
import { MatRadioGroup, MatRadioButton } from '@angular/material/radio';
import { MatButton } from '@angular/material/button';
import { MatStepperNext, MatStepperPrevious } from '@angular/material/stepper';
import { MatIcon } from '@angular/material/icon';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout-delivery',
    templateUrl: './checkout-delivery.component.html',
    styleUrls: ['./checkout-delivery.component.sass'],
    imports: [ReactiveFormsModule, MatRadioGroup, MatRadioButton, MatButton, MatStepperNext, MatStepperPrevious, MatIcon, CurrencyPipe]
})
export class CheckoutDeliveryComponent {
  private checkoutService = inject(CheckoutService);
  private basketService = inject(BasketService);

  readonly checkoutForm = input.required<FormGroup>();
  readonly deliveryMethods = toSignal(this.checkoutService.getDeliveryMethods(), {initialValue: [] as DeliveryMethod[]});

  setShippingPrice(deliveryMethod: DeliveryMethod) {
    this.basketService.setShippingPrice(deliveryMethod);
  }
}
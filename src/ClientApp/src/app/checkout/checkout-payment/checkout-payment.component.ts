import {MatStepperPrevious} from '@angular/material/stepper';
import {environment} from '../../../environments/environment';
import { Component, ElementRef, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject, input, viewChild } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import {NavigationExtras, Router} from '@angular/router';
import {Address} from '../../shared/models/address';
import {Basket} from '../../shared/models/basket';
import {OrderToCreate} from '../../shared/models/order';
import {
  loadStripe,
  Stripe,
  StripeCardCvcElement,
  StripeCardExpiryElement,
  StripeCardNumberElement
} from '@stripe/stripe-js';
import {firstValueFrom} from 'rxjs';
import {BasketService} from '../../basket/basket.service';
import {ToastService} from '../../core/services/toast.service';
import {CheckoutService} from '../checkout.service';

import { MatError, MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { MatIcon } from '@angular/material/icon';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout-payment',
    templateUrl: './checkout-payment.component.html',
    styleUrls: ['./checkout-payment.component.sass'],
    imports: [ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatIcon, MatButton, MatStepperPrevious]
})
export class CheckoutPaymentComponent implements OnInit {
  private basketService = inject(BasketService);
  private checkoutService = inject(CheckoutService);
  private toast = inject(ToastService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  readonly checkoutForm = input<FormGroup>(new FormGroup({}));
  readonly cardNumberElement = viewChild<ElementRef>('cardNumber');
  readonly cardExpiryElement = viewChild<ElementRef>('cardExpiry');
  readonly cardCvcElement = viewChild<ElementRef>('cardCvc');
  stripe: Stripe | null = null;
  cardNumber?: StripeCardNumberElement;
  cardExpiry?: StripeCardExpiryElement;
  cardCvc?: StripeCardCvcElement;
  cardNumberComplete = false;
  cardExpiryComplete = false;
  cardCvcComplete = false;
  cardErrors: any;
  loading = false;

  ngOnInit(): void {
    loadStripe(environment.stripePublishableKey).then(stripe => {
      this.stripe = stripe;
      const elements = stripe?.elements();
      if (elements) {
        this.cardNumber = elements.create('cardNumber', {style: this.cardStyle()});
        this.cardNumber.mount(this.cardNumberElement()?.nativeElement);
        this.cardNumber.on('change', event => {
          this.cardNumberComplete = event.complete;
          this.cardErrors = event.error ? event.error.message : null;
          this.cdr.markForCheck();
        });

        this.cardExpiry = elements.create('cardExpiry', {style: this.cardStyle()});
        this.cardExpiry.mount(this.cardExpiryElement()?.nativeElement);
        this.cardExpiry.on('change', event => {
          this.cardExpiryComplete = event.complete;
          this.cardErrors = event.error ? event.error.message : null;
          this.cdr.markForCheck();
        });

        this.cardCvc = elements.create('cardCvc', {style: this.cardStyle()});
        this.cardCvc.mount(this.cardCvcElement()?.nativeElement);
        this.cardCvc.on('change', event => {
          this.cardCvcComplete = event.complete;
          this.cardErrors = event.error ? event.error.message : null;
          this.cdr.markForCheck();
        });
      }
    });
  }

  /** Stripe renders the card fields in its own iframes, so they get the theme's colours and font explicitly. */
  private cardStyle() {
    return {
      base: {
        color: this.resolveColor('--fct-ink'),
        fontFamily: '"Hanken Grotesk Variable", system-ui, sans-serif',
        fontSize: '16px',
        '::placeholder': {color: this.resolveColor('--fct-graphite')}
      },
      invalid: {color: this.resolveColor('--fct-danger')}
    };
  }

  // Theme tokens are light-dark() expressions; only a computed `color` turns them into a value Stripe understands.
  private resolveColor(token: string): string {
    const probe = document.createElement('span');
    probe.style.color = `var(${token})`;
    document.body.appendChild(probe);
    const color = getComputedStyle(probe).color;
    probe.remove();
    return color;
  }

  get paymentFormComplete() {
    return  this.cardNumberComplete
      && this.cardExpiryComplete
      && this.cardCvcComplete
      && !!this.checkoutForm().get('paymentForm')?.valid;
  }

  async submitOrder() {
    this.loading = true;
    const basket = this.basketService.getCurrentBasketValue();
    if (!basket) throw new Error('cannot get basket');
    try {
      const createdOrder = await this.createOrder(basket);
      const paymentResult = await this.confirmPaymentWithStripe(basket);
      if (paymentResult.paymentIntent) {
        this.basketService.deleteBasket(basket);
        const navigationExtras: NavigationExtras = { state: createdOrder };
        this.router.navigate(['checkout/success'], navigationExtras);
      } else {
        this.toast.error(paymentResult.error.message ?? 'The payment could not be completed.');
      }
    } catch (error: any) {
      this.toast.error(error.message);
    } finally {
      this.loading = false;
    }
  }

  private async confirmPaymentWithStripe(basket: Basket | null) {
    if (!basket) throw new Error('Basket is null');
    const result = this.stripe?.confirmCardPayment(basket.clientSecret!, {
      payment_method: {
        card: this.cardNumber!,
        billing_details: {
          name: this.checkoutForm()?.get('paymentForm')?.get('nameOnCard')?.value
        }
      }
    });
    if (!result) throw new Error('Problem attempting payment with stripe');
    return result;
  }

  private async createOrder(basket: Basket | null) {
    if (!basket) throw new Error('Basket is null');
    const orderToCreate = this.getOrderToCreate(basket);
    return firstValueFrom(this.checkoutService.createOrder(orderToCreate));
  }

  private getOrderToCreate(basket: Basket): OrderToCreate {
    const checkoutForm = this.checkoutForm();
    const deliveryMethodId = checkoutForm?.get('deliveryForm')?.get('deliveryMethod')?.value;
    const shipToAddress = checkoutForm?.get('addressForm')?.value as Address;
    if (!deliveryMethodId || !shipToAddress) throw new Error('Problem with basket');
    return {
      basketId: basket.id,
      deliveryMethodId: deliveryMethodId,
      shipToAddress: shipToAddress
    };
  }
}

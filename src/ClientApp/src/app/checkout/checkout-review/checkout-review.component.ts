import {CdkStepper} from '@angular/cdk/stepper';
import { Component, ChangeDetectionStrategy, inject, input } from '@angular/core';
import {ToastService} from '../../core/services/toast.service';
import {BasketService} from '../../basket/basket.service';
import { BasketSummaryComponent } from '../../shared/basket-summary/basket-summary.component';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout-review',
    templateUrl: './checkout-review.component.html',
    styleUrls: ['./checkout-review.component.sass'],
    imports: [BasketSummaryComponent, MatButton, MatIcon]
})
export class CheckoutReviewComponent {
  private basketService = inject(BasketService);
  private toast = inject(ToastService);

  readonly appStepper = input<CdkStepper>();

  createPaymentIntent() {
    this.basketService.createPaymentIntent().subscribe({
      next: () => {
        this.appStepper()?.next();
      },
      error: error => this.toast.error(error.message)
    })
  }
}
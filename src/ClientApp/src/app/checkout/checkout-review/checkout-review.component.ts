import {CdkStepper} from '@angular/cdk/stepper';
import {Component, Input, ChangeDetectionStrategy} from '@angular/core';
import {ToastService} from '../../core/services/toast.service';
import {BasketService} from '../../basket/basket.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  standalone: false,
  selector: 'app-checkout-review',
  templateUrl: './checkout-review.component.html',
  styleUrls: ['./checkout-review.component.sass']
})
export class CheckoutReviewComponent {
  @Input() appStepper?: CdkStepper;

  constructor(private basketService: BasketService, private toast: ToastService) {
  }

  createPaymentIntent() {
    this.basketService.createPaymentIntent().subscribe({
      next: () => {
        this.appStepper?.next();
      },
      error: error => this.toast.error(error.message)
    })
  }
}
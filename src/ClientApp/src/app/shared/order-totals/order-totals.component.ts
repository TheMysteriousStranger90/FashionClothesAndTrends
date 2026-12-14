import {ChangeDetectionStrategy, Component, inject, input} from '@angular/core';
import {CurrencyPipe} from '@angular/common';
import {BasketService} from '../../basket/basket.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-order-totals',
  templateUrl: './order-totals.component.html',
  styleUrl: './order-totals.component.sass',
  imports: [CurrencyPipe]
})
export class OrderTotalsComponent {
  protected readonly basketService = inject(BasketService);
  /** Before a delivery method is chosen, shipping shows as "calculated at checkout" rather than $0. */
  readonly shippingChosen = input(false);
}
import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';
import {BasketService} from '../basket.service';
import {BasketItem} from '../../shared/models/basket';
import {BasketSummaryComponent} from '../../shared/basket-summary/basket-summary.component';
import {OrderTotalsComponent} from '../../shared/order-totals/order-totals.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-basket',
  templateUrl: './basket.component.html',
  styleUrl: './basket.component.sass',
  imports: [RouterLink, MatButton, BasketSummaryComponent, OrderTotalsComponent]
})
export class BasketComponent {
  protected readonly basketService = inject(BasketService);

  incrementQuantity(item: BasketItem): void {
    this.basketService.addItemToBasket(item);
  }

  removeItem(event: {id: string; quantity: number}): void {
    this.basketService.removeItemFromBasket(event.id, event.quantity);
  }
}
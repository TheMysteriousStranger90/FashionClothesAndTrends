import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import {BasketService} from '../basket.service';
import {BasketItem} from '../../shared/models/basket';
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent } from '@angular/material/card';
import { AsyncPipe } from '@angular/common';
import { BasketSummaryComponent } from '../../shared/basket-summary/basket-summary.component';
import { OrderTotalsComponent } from '../../shared/order-totals/order-totals.component';
import { MatButton } from '@angular/material/button';
import { RouterLink } from '@angular/router';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-basket',
    templateUrl: './basket.component.html',
    styleUrls: ['./basket.component.sass'],
    imports: [MatCard, MatCardHeader, MatCardTitle, MatCardContent, BasketSummaryComponent, OrderTotalsComponent, MatButton, RouterLink, AsyncPipe]
})
export class BasketComponent {
  basketService = inject(BasketService);


  incrementQuantity(item: BasketItem) {
    this.basketService.addItemToBasket(item);
  }

  removeItem(event: { id: string, quantity: number }) {
    this.basketService.removeItemFromBasket(event.id, event.quantity);
  }

  isBasketEmpty(): boolean {
    return this.basketService.isBasketEmpty();
  }
}
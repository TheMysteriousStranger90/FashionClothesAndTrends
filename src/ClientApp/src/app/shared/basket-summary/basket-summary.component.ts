import {ChangeDetectionStrategy, Component, inject, input, output} from '@angular/core';
import {CurrencyPipe} from '@angular/common';
import {RouterLink} from '@angular/router';
import {MatIconButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {BasketItem} from '../models/basket';
import {BasketService} from '../../basket/basket.service';
import {finalPrice} from '../../shop/pricing';
import {PRODUCT_IMAGE_FALLBACK, useFallbackImage} from '../../shop/product-image';

/** The basket's lines: editable on the basket page, read-only in the checkout review. */
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-basket-summary',
  templateUrl: './basket-summary.component.html',
  styleUrl: './basket-summary.component.sass',
  imports: [RouterLink, MatIconButton, MatIcon, CurrencyPipe]
})
export class BasketSummaryComponent {
  protected readonly basketService = inject(BasketService);
  protected readonly fallbackImage = PRODUCT_IMAGE_FALLBACK;
  protected readonly useFallbackImage = useFallbackImage;

  readonly addItem = output<BasketItem>();
  readonly removeItem = output<{id: string; quantity: number}>();
  readonly isBasket = input(true);

  protected unitPrice(item: BasketItem): number {
    return finalPrice(item);
  }

  addBasketItem(item: BasketItem): void {
    this.addItem.emit(item);
  }

  removeBasketItem(id: string, quantity = 1): void {
    this.removeItem.emit({id, quantity});
  }
}
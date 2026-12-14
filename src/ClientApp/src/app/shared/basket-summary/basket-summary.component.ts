import { Component, ChangeDetectionStrategy, inject, input, output } from '@angular/core';
import {BasketItem} from '../models/basket';
import {BasketService} from '../../basket/basket.service';
import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { MatIconButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-basket-summary',
    templateUrl: './basket-summary.component.html',
    styleUrls: ['./basket-summary.component.sass'],
    imports: [MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, RouterLink, MatIconButton, MatIcon, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow, AsyncPipe, CurrencyPipe]
})
export class BasketSummaryComponent {
  basketService = inject(BasketService);

  readonly addItem = output<BasketItem>();
  readonly removeItem = output<{
    id: string;
    quantity: number;
}>();
  readonly isBasket = input(true);

  displayedColumns: string[] = ['product', 'price', 'quantity', 'total', 'remove'];

  addBasketItem(item: BasketItem) {
    this.addItem.emit(item);
  }

  removeBasketItem(id: string, quantity = 1) {
    this.removeItem.emit({id, quantity});
  }
}

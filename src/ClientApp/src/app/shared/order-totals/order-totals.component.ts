import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import {BasketService} from '../../basket/basket.service';
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent } from '@angular/material/card';
import { AsyncPipe, CurrencyPipe } from '@angular/common';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-order-totals',
    templateUrl: './order-totals.component.html',
    styleUrls: ['./order-totals.component.sass'],
    imports: [MatCard, MatCardHeader, MatCardTitle, MatCardContent, AsyncPipe, CurrencyPipe]
})
export class OrderTotalsComponent {
  basketService = inject(BasketService);

}

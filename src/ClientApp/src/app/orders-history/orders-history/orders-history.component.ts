import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {toSignal} from '@angular/core/rxjs-interop';
import {CurrencyPipe, DatePipe} from '@angular/common';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';
import {OrdersHistoryService} from '../orders-history.service';
import {OrderHistoryToReturn} from '../../shared/models/order-history-to-return';
import {OrderStatusComponent} from '../../orders/order-status.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-orders-history',
  templateUrl: './orders-history.component.html',
  styleUrl: './orders-history.component.sass',
  imports: [RouterLink, MatButton, OrderStatusComponent, CurrencyPipe, DatePipe]
})
export class OrdersHistoryComponent {
  protected readonly histories = toSignal<OrderHistoryToReturn[] | undefined>(
    inject(OrdersHistoryService).getOrderHistoriesByUserId(), {initialValue: undefined});
}
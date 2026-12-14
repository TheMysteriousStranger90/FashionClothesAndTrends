import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {toSignal} from '@angular/core/rxjs-interop';
import {CurrencyPipe, DatePipe, SlicePipe} from '@angular/common';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {OrdersService} from '../orders.service';
import {OrderToReturn} from '../../shared/models/order-to-return';
import {OrderStatusComponent} from '../order-status.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-orders',
  templateUrl: './orders.component.html',
  styleUrl: './orders.component.sass',
  imports: [RouterLink, MatButton, MatIcon, OrderStatusComponent, CurrencyPipe, DatePipe, SlicePipe]
})
export class OrdersComponent {
  protected readonly orders = toSignal<OrderToReturn[] | undefined>(inject(OrdersService).getOrdersForUser(), {initialValue: undefined});

  protected itemCount(order: OrderToReturn): number {
    return order.orderItems.reduce((sum, item) => sum + item.quantity, 0);
  }
}
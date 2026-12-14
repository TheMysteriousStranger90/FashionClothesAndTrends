import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { OrdersHistoryService } from '../orders-history.service';
import { ActivatedRoute } from '@angular/router';
import { OrderHistoryToReturn } from '../../shared/models/order-history-to-return';
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent } from '@angular/material/card';
import { CurrencyPipe, DatePipe } from '@angular/common';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-orders-history',
    templateUrl: './orders-history.component.html',
    styleUrls: ['./orders-history.component.sass'],
    imports: [MatCard, MatCardHeader, MatCardTitle, MatCardContent, CurrencyPipe, DatePipe]
})
export class OrdersHistoryComponent implements OnInit {
  private ordersHistoryService = inject(OrdersHistoryService);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);


  orderHistories: OrderHistoryToReturn[] = [];
  displayedColumns: string[] = ['order', 'date', 'total', 'status'];

  ngOnInit(): void {
    this.loadOrderHistories();
  }

  loadOrderHistories() {
    this.ordersHistoryService.getOrderHistoriesByUserId().subscribe({
      next: (orderHistories) => {
        this.orderHistories = orderHistories;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading orders:', error)
    });
  }
}

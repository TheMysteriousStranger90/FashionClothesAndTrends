import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { OrderToReturn } from '../../shared/models/order-to-return';
import { OrdersService } from '../orders.service';
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent } from '@angular/material/card';
import { MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe } from '@angular/common';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-orders',
    templateUrl: './orders.component.html',
    styleUrls: ['./orders.component.sass'],
    imports: [MatCard, MatCardHeader, MatCardTitle, MatCardContent, MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow, RouterLink, CurrencyPipe, DatePipe]
})
export class OrdersComponent implements OnInit {
  private orderService = inject(OrdersService);
  private cdr = inject(ChangeDetectorRef);


  orders: OrderToReturn[] = [];
  displayedColumns: string[] = ['order', 'date', 'total', 'status'];

  ngOnInit(): void {
    this.getOrders();
  }

  getOrders() {
    this.orderService.getOrdersForUser().subscribe({
      next: orders => {
        this.orders = orders;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading orders:', error)
    });
  }
}

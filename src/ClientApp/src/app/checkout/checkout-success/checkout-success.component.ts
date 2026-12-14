import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {Order} from '../../shared/models/order';
import {CurrencyPipe, SlicePipe} from '@angular/common';
import { MatIcon } from '@angular/material/icon';

import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout-success',
    templateUrl: './checkout-success.component.html',
    styleUrls: ['./checkout-success.component.sass'],
    imports: [MatIcon, MatButton, RouterLink, CurrencyPipe, SlicePipe]
})

export class CheckoutSuccessComponent {
  private router = inject(Router);

  order?: Order;

  constructor() {
    const navigation = this.router.getCurrentNavigation();
    this.order = navigation?.extras?.state as Order
  }
}

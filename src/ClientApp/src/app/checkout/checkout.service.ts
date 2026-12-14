import {HttpClient} from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import {map} from 'rxjs';
import {environment} from '../../environments/environment';
import {Order, OrderToCreate} from '../shared/models/order';
import {DeliveryMethod} from '../shared/models/delivery-method';

@Injectable({
  providedIn: 'root'
})
export class CheckoutService {
  private http = inject(HttpClient);

  baseUrl = environment.apiUrl;

  createOrder(order: OrderToCreate) {
    return this.http.post<Order>(this.baseUrl + 'orders', order);
  }

  getDeliveryMethods() {
    return this.http.get<DeliveryMethod[]>(this.baseUrl + 'orders/delivery-methods').pipe(
      map(dm => {
        return dm.sort((a, b) => b.price - a.price)
      })
    )
  }
}
import { Injectable, inject } from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {Observable} from 'rxjs';
import {environment} from '../../environments/environment';
import {OrderHistoryToReturn} from '../shared/models/order-history-to-return';

@Injectable({
  providedIn: 'root'
})
export class OrdersHistoryService {
  private http = inject(HttpClient);


  baseUrl = environment.apiUrl;

  getOrderHistoriesByUserId(): Observable<OrderHistoryToReturn[]> {
    return this.http.get<OrderHistoryToReturn[]>(`${this.baseUrl}ordershistory/user`);
  }

  getOrderHistoryById(id: string): Observable<OrderHistoryToReturn> {
    return this.http.get<OrderHistoryToReturn>(`${this.baseUrl}ordershistory/order/${id}`);
  }
}

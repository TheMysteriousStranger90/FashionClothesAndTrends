import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { ApplyCoupon } from '../../shared/models/apply-coupon';
import { Coupon } from '../../shared/models/coupon';
import { CreateCoupon } from '../../shared/models/create-coupon';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CouponService {
  private http = inject(HttpClient);

  baseUrl = environment.apiUrl;

  getAllCoupons(): Observable<Coupon[]> {
    return this.http.get<Coupon[]>(`${this.baseUrl}coupon/all`);
  }

  createCoupon(coupon: CreateCoupon): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}coupon`, coupon);
  }

  applyCoupon(applyCoupon: ApplyCoupon, callback: () => void): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}coupon/apply`, applyCoupon).pipe(
      map(() => {
        callback();
      })
    );
  }
}

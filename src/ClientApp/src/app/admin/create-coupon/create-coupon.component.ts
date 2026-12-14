import { Component, OnInit, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CouponService } from '../../core/services/coupon.service';
import { Coupon } from '../../shared/models/coupon';
import { CreateCoupon } from '../../shared/models/create-coupon';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { DatePipe } from '@angular/common';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-create-coupon',
    templateUrl: './create-coupon.component.html',
    styleUrls: ['./create-coupon.component.sass'],
    imports: [MatCard, MatCardContent, ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatButton, DatePipe]
})
export class CreateCouponComponent implements OnInit {
  private fb = inject(FormBuilder);
  private couponService = inject(CouponService);

  couponForm: FormGroup;
  readonly coupons = signal<Coupon[]>([]);

  constructor() {
    this.couponForm = this.fb.group({
      discountPercentage: ['', [Validators.required, Validators.min(1), Validators.max(100)]],
      expiryDate: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadCoupons();
  }

  loadCoupons(): void {
    this.couponService.getAllCoupons().subscribe({
      next: coupons => this.coupons.set(coupons)
    });
  }

  createCoupon(): void {
    if (this.couponForm.valid) {
      const newCoupon: CreateCoupon = this.couponForm.value;
      this.couponService.createCoupon(newCoupon).subscribe({
        next: () => {
          this.loadCoupons();
          this.couponForm.reset();
        }
      });
    }
  }
}

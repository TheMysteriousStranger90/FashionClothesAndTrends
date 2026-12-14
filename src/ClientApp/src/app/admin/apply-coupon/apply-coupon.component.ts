import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { CouponService } from '../../core/services/coupon.service';
import { ToastService } from '../../core/services/toast.service';
import { ApplyCoupon } from '../../shared/models/apply-coupon';
import { ClothingItem } from '../../shared/models/clothing-item';
import { Coupon } from '../../shared/models/coupon';
import { ShopService } from '../../shop/shop.service';
import { MatCard, MatCardContent } from '@angular/material/card';

import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatSelect, MatOption } from '@angular/material/select';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-apply-coupon',
    templateUrl: './apply-coupon.component.html',
    styleUrls: ['./apply-coupon.component.sass'],
    imports: [MatCard, MatCardContent, MatFormField, MatLabel, MatSelect, MatOption, MatButton]
})
export class ApplyCouponComponent implements OnInit {
  private couponService = inject(CouponService);
  private shopService = inject(ShopService);
  private cdr = inject(ChangeDetectorRef);
  private toast = inject(ToastService);

  clothingItems: ClothingItem[] = [];
  coupons: Coupon[] = [];
  selectedClothingItem: ClothingItem | null = null;
  selectedCoupon: Coupon | null = null;

  ngOnInit(): void {
    this.loadClothingItems();
  }

  loadClothingItems(): void {
    this.shopService.getAllClothingItems().subscribe({
      next: (items) => {
        this.clothingItems = items;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading clothing items', error)
    });
  }

  onClothingItemSelect(item: ClothingItem): void {
    this.selectedClothingItem = item;
    this.loadCoupons();
  }

  loadCoupons(): void {
    this.couponService.getAllCoupons().subscribe({
      next: (coupons) => {
        this.coupons = coupons;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading coupons', error)
    });
  }

  onCouponSelect(coupon: Coupon): void {
    this.selectedCoupon = coupon;
  }

  applyCoupon(): void {
    if (this.selectedClothingItem && this.selectedCoupon) {
      const applyCoupon: ApplyCoupon = {
        clothingItemId: this.selectedClothingItem.id,
        couponCodeId: this.selectedCoupon.id
      };

      this.couponService.applyCoupon(applyCoupon, () => {
        this.shopService.clearCache();
        this.shopService.getClothingItems(true).subscribe({
          next: (response) => {
            const cacheKey = Object.values(this.shopService.getShopParams()).join('-');
            this.shopService.updateCache(cacheKey, response);
          },
          error: (error) => console.error('Error updating cache', error)
        });
      }).subscribe({
        next: () => this.toast.success('Coupon applied'),
        error: (error) => console.error('Error applying coupon', error)
      });
    }
  }
}

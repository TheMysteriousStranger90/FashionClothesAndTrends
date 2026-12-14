import { Component, ElementRef, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject, viewChild } from '@angular/core';
import {Category, ClothingParams, Gender, Size} from '../../shared/models/clothing-params';
import {ShopService} from '../shop.service';
import {Brand} from '../../shared/models/brand';
import {ClothingItem} from '../../shared/models/clothing-item';
import { MatSelectChange, MatSelect, MatOption } from '@angular/material/select';
import { PageEvent, MatPaginator } from '@angular/material/paginator';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatFormField, MatLabel } from '@angular/material/form-field';

import { MatInput } from '@angular/material/input';
import { MatButton } from '@angular/material/button';
import { MatNavList, MatListItem } from '@angular/material/list';
import { ClothingItemComponent } from '../clothing-item/clothing-item.component';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-shop',
    templateUrl: './shop.component.html',
    styleUrls: ['./shop.component.sass'],
    imports: [MatCard, MatCardContent, MatFormField, MatLabel, MatSelect, MatOption, MatInput, MatButton, MatNavList, MatListItem, ClothingItemComponent, MatPaginator]
})
export class ShopComponent implements OnInit {
  private shopService = inject(ShopService);
  private cdr = inject(ChangeDetectorRef);


  readonly searchTerm = viewChild<ElementRef>('search');
  products: ClothingItem[] = [];
  brands: Brand[] = [];
  clothingParams = new ClothingParams();
  sortOptions = [
    {name: 'Alphabetical', value: 'name'},
    {name: 'Price: Low to high', value: 'priceAsc'},
    {name: 'Price: High to low', value: 'priceDesc'},
  ];
  genderOptions = [null, ...Object.values(Gender)];
  categoryOptions = [null, ...Object.values(Category)];
  sizeOptions = [null, ...Object.values(Size)];
  totalCount = 0;

  constructor() {
    const shopService = this.shopService;

    this.clothingParams = shopService.getShopParams();
  }

  ngOnInit(): void {
    this.getProducts();
    this.getBrands();
  }

  getProducts() {
    this.shopService.getClothingItems().subscribe({
      next: response => {
        this.products = response.data;
        this.totalCount = response.count;
        this.cdr.markForCheck();
      }
    })
  }

  getBrands() {
    this.shopService.getBrands().subscribe({
      next: response => {
        this.brands = [{id: '', name: 'All', description: ''}, ...response]
        this.cdr.markForCheck();
      }
    })
  }

  onBrandSelected(brandId: string) {
    const params = this.shopService.getShopParams();
    params.clothingBrandId = brandId;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onSortSelected(event: MatSelectChange) {
    const params = this.shopService.getShopParams();
    params.sort = event.value;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onGenderSelected(event: MatSelectChange) {
    const params = this.shopService.getShopParams();
    params.gender = event.value;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onCategorySelected(event: MatSelectChange) {
    const params = this.shopService.getShopParams();
    params.category = event.value;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onSizeSelected(event: MatSelectChange) {
    const params = this.shopService.getShopParams();
    params.size = event.value;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onPageChanged(event: PageEvent) {
    const params = this.shopService.getShopParams();
    if (params.pageIndex !== event.pageIndex + 1 || params.pageSize !== event.pageSize) {
      params.pageIndex = event.pageIndex + 1;
      params.pageSize = event.pageSize;
      this.shopService.setShopParams(params);
      this.clothingParams = params;
      this.getProducts();
    }
  }

  onSearch() {
    const params = this.shopService.getShopParams();
    params.search = this.searchTerm()?.nativeElement.value;
    params.pageIndex = 1;
    this.shopService.setShopParams(params);
    this.clothingParams = params;
    this.getProducts();
  }

  onReset() {
    const searchTerm = this.searchTerm();
    if (searchTerm) searchTerm.nativeElement.value = '';
    this.clothingParams = new ClothingParams();
    this.shopService.setShopParams(this.clothingParams);
    this.getProducts();
  }
}

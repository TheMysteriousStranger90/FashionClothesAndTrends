import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject, viewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormGroupDirective, ReactiveFormsModule } from '@angular/forms';
import { ClothingItem } from '../../shared/models/clothing-item';
import { CreateClothingItem } from '../../shared/models/create-clothing-item';
import { Brand } from '../../shared/models/brand';
import { ShopService } from '../../shop/shop.service';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';

import { MatSelect, MatOption } from '@angular/material/select';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-create-clothing-item',
    templateUrl: './create-clothing-item.component.html',
    styleUrls: ['./create-clothing-item.component.sass'],
    imports: [MatCard, MatCardContent, ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatSelect, MatOption, MatButton]
})
export class CreateClothingItemComponent implements OnInit {
  private fb = inject(FormBuilder);
  private shopService = inject(ShopService);
  private cdr = inject(ChangeDetectorRef);

  readonly formDirective = viewChild.required(FormGroupDirective);
  clothingItemForm: FormGroup;
  brands: Brand[] = [];
  clothingItems: ClothingItem[] = [];
  genders = ['Male', 'Female', 'Kids'];
  sizes = ['XS', 'S', 'M', 'L', 'XL', 'XXL'];
  categories = ['Top', 'Bottom', 'Outerwear', 'Accessories', 'Shoes', 'Bags', 'Jewelry'];

  constructor() {
    this.clothingItemForm = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required],
      price: ['', Validators.required],
      gender: ['', Validators.required],
      size: ['', Validators.required],
      category: ['', Validators.required],
      brand: ['', Validators.required],
      isInStock: [true, Validators.required],
      pictureUrl: [null]
    });
  }

  ngOnInit(): void {
    this.loadBrands();
    this.loadClothingItems();
  }

  loadBrands(): void {
    this.shopService.getBrands().subscribe({
      next: (brands) => {
        this.brands = brands;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading brands', error)
    });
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

  createClothingItem(): void {
    if (this.clothingItemForm.valid) {
      const newClothingItem: CreateClothingItem = this.clothingItemForm.value;
      this.shopService.addClothingItem(newClothingItem).subscribe({
        next: () => {
          this.formDirective().resetForm();
          this.loadClothingItems();
        },
        error: (err) => console.error(err)
      });
    }
  }

  deleteClothingItem(id: string): void {
    this.shopService.removeClothingItem(id).subscribe({
      next: () => {
        this.loadClothingItems();
        this.cdr.markForCheck();
      },
      error: (err) => console.error(err)
    });
  }
}

import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject, viewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormGroupDirective, ReactiveFormsModule } from '@angular/forms';
import { Brand } from '../../shared/models/brand';
import { CreateBrand } from '../../shared/models/create-brand';
import { ShopService } from '../../shop/shop.service';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';

import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-create-brand',
    templateUrl: './create-brand.component.html',
    styleUrls: ['./create-brand.component.sass'],
    imports: [MatCard, MatCardContent, ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatButton]
})
export class CreateBrandComponent implements OnInit {
  private fb = inject(FormBuilder);
  private shopService = inject(ShopService);
  private cdr = inject(ChangeDetectorRef);

  readonly formDirective = viewChild.required(FormGroupDirective);
  brandForm: FormGroup;
  brands: Brand[] = [];

  constructor() {
    this.brandForm = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadBrands();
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

  createBrand(): void {
    if (this.brandForm.valid) {
      const newBrand: CreateBrand = this.brandForm.value;
      this.shopService.addClothingBrand(newBrand).subscribe({
        next: () => {
          this.formDirective().resetForm();
          this.loadBrands();
        },
        error: (err) => console.error(err)
      });
    }
  }
}

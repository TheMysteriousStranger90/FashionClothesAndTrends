import {ChangeDetectionStrategy, Component, OnInit, inject, signal} from '@angular/core';
import {ActivatedRoute} from '@angular/router';
import {MatFormField, MatLabel, MatPrefix} from '@angular/material/form-field';
import {MatOption, MatSelect} from '@angular/material/select';
import {MatInput} from '@angular/material/input';
import {MatButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {MatPaginator, PageEvent} from '@angular/material/paginator';
import {Category, ClothingParams, Gender, Size} from '../../shared/models/clothing-params';
import {Brand} from '../../shared/models/brand';
import {ClothingItem} from '../../shared/models/clothing-item';
import {ShopService} from '../shop.service';
import {ClothingItemComponent} from '../clothing-item/clothing-item.component';

type Filters = Partial<Pick<ClothingParams, 'clothingBrandId' | 'gender' | 'category' | 'size' | 'sort' | 'search'>>;

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-shop',
  templateUrl: './shop.component.html',
  styleUrl: './shop.component.sass',
  imports: [MatFormField, MatLabel, MatPrefix, MatSelect, MatOption, MatInput, MatButton, MatIcon, MatPaginator,
    ClothingItemComponent]
})
export class ShopComponent implements OnInit {
  private readonly shopService = inject(ShopService);
  private readonly route = inject(ActivatedRoute);

  protected readonly products = signal<ClothingItem[]>([]);
  protected readonly brands = signal<Brand[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly loading = signal(true);
  protected readonly params = signal<ClothingParams>({...this.shopService.getShopParams()});

  protected readonly sortOptions = [
    {name: 'Name', value: 'name'},
    {name: 'Price: low to high', value: 'priceAsc'},
    {name: 'Price: high to low', value: 'priceDesc'}
  ];
  protected readonly genderOptions = Object.values(Gender);
  protected readonly categoryOptions = Object.values(Category);
  protected readonly sizeOptions = Object.values(Size);
  protected readonly pageSizeOptions = [6, 12, 24];

  ngOnInit(): void {
    // Links such as /shop?gender=Female (from the home page) open the shop already filtered.
    const query = this.route.snapshot.queryParamMap;
    const fromLink: Filters = {};
    const gender = query.get('gender');
    const category = query.get('category');
    if (gender && this.genderOptions.includes(gender as Gender)) fromLink.gender = gender as Gender;
    if (category && this.categoryOptions.includes(category as Category)) fromLink.category = category as Category;

    if (Object.keys(fromLink).length > 0) {
      this.applyFilters({...new ClothingParams(), ...fromLink});
    } else {
      this.loadProducts();
    }

    this.shopService.getBrands().subscribe(brands =>
      this.brands.set([{id: '', name: 'All brands', description: ''}, ...brands]));
  }

  protected filter(change: Filters): void {
    this.applyFilters({...this.params(), ...change});
  }

  protected onSearch(term: string): void {
    this.filter({search: term.trim()});
  }

  protected onReset(searchInput: HTMLInputElement): void {
    searchInput.value = '';
    this.applyFilters(new ClothingParams());
  }

  protected onPageChanged(event: PageEvent): void {
    this.setParams({...this.params(), pageIndex: event.pageIndex + 1, pageSize: event.pageSize});
  }

  protected isBrandSelected(brand: Brand): boolean {
    return brand.id === (this.params().clothingBrandId ?? '');
  }

  private applyFilters(params: ClothingParams): void {
    // Any filter change starts again from the first page.
    this.setParams({...params, pageSize: this.params().pageSize, pageIndex: 1});
  }

  private setParams(params: ClothingParams): void {
    this.params.set(params);
    this.shopService.setShopParams({...params});
    this.loadProducts();
  }

  private loadProducts(): void {
    this.loading.set(true);
    this.shopService.getClothingItems().subscribe({
      next: response => {
        this.products.set(response.data);
        this.totalCount.set(response.count);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}

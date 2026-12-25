import {TestBed} from '@angular/core/testing';
import {signal} from '@angular/core';
import {Router} from '@angular/router';
import {BasketService} from '../../basket/basket.service';
import {testProviders} from '../../../testing/test-providers';
import {FavoritesService} from '../../favorites/favorites.service';
import {ClothingItem} from '../../shared/models/clothing-item';
import {ClothingItemComponent} from './clothing-item.component';

describe('ClothingItemComponent', () => {
  const product: ClothingItem = {
    id: 'p1', name: 'Tweed jacket', description: '', price: 200, gender: 'Female', size: 'M',
    category: 'Outerwear', discount: 25, isInStock: true, pictureUrl: 'jacket.jpg', brand: 'Chanel',
    clothingItemPhotos: []
  };

  function render(item: ClothingItem) {
    TestBed.configureTestingModule({
      imports: [ClothingItemComponent],
      providers: [...testProviders, {provide: FavoritesService, useValue: {favoriteIds: signal(new Set<string>()), ensureLoaded: vi.fn()}}]
    });
    const fixture = TestBed.createComponent(ClothingItemComponent);
    fixture.componentRef.setInput('product', item);
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('shows the brand, the discounted price and the original price', () => {
    const element = render(product);

    expect(element.querySelector('.card__brand')?.textContent).toContain('Chanel');
    expect(element.querySelector('.card__badge')?.textContent).toContain('25%');
    expect(element.querySelector('.card__price-now')?.textContent).toContain('$150.00');
    expect(element.querySelector('.card__price-was')?.textContent).toContain('$200.00');
  });

  it('shows a single price when there is no discount', () => {
    const element = render({...product, discount: null});

    expect(element.querySelector('.card__badge')).toBeNull();
    expect(element.querySelector('.card__price')?.textContent?.trim()).toBe('$200.00');
  });

  it('asks a visitor to sign in instead of sending a request that would be refused', () => {
    const element = render(product);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const addItem = vi.spyOn(TestBed.inject(BasketService), 'addItemToBasket');

    element.querySelector<HTMLButtonElement>('.card__add')!.click();

    expect(addItem).not.toHaveBeenCalled();
    expect(navigate).toHaveBeenCalledWith(['/account/login'], {queryParams: {returnUrl: '/'}});
  });

  it('hides favourites and wishlist from visitors', () => {
    const element = render(product);

    expect(element.querySelector('.card__fav')).toBeNull();
    expect(element.querySelector('.card__wish')).toBeNull();
  });
});

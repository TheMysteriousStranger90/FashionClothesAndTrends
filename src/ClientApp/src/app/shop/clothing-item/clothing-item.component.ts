import {ChangeDetectionStrategy, Component, computed, effect, inject, input} from '@angular/core';
import {toSignal} from '@angular/core/rxjs-interop';
import {CurrencyPipe} from '@angular/common';
import {RouterLink} from '@angular/router';
import {MatButton, MatIconButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {MatTooltip} from '@angular/material/tooltip';
import {ToastService} from '../../core/services/toast.service';
import {AccountService} from '../../account/account.service';
import {BasketService} from '../../basket/basket.service';
import {FavoritesService} from '../../favorites/favorites.service';
import {ClothingItem} from '../../shared/models/clothing-item';
import {SharedService} from '../../wishlist/shared.service';
import {WishlistService} from '../../wishlist/wishlist.service';
import {finalPrice, hasDiscount} from '../pricing';
import {PRODUCT_IMAGE_FALLBACK, useFallbackImage} from '../product-image';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-clothing-item',
  templateUrl: './clothing-item.component.html',
  styleUrl: './clothing-item.component.sass',
  imports: [RouterLink, MatButton, MatIconButton, MatIcon, MatTooltip, CurrencyPipe]
})
export class ClothingItemComponent {
  protected readonly fallbackImage = PRODUCT_IMAGE_FALLBACK;
  protected readonly useFallbackImage = useFallbackImage;
  private readonly basketService = inject(BasketService);
  private readonly favoritesService = inject(FavoritesService);
  private readonly wishlistService = inject(WishlistService);
  private readonly toast = inject(ToastService);
  protected readonly accountService = inject(AccountService);

  readonly product = input.required<ClothingItem>();

  private readonly defaultWishlistId = toSignal(inject(SharedService).defaultWishlistId$, {initialValue: null});
  protected readonly isFavorite = computed(() => this.favoritesService.favoriteIds().has(this.product().id));
  protected readonly hasDiscount = computed(() => hasDiscount(this.product()));
  protected readonly finalPrice = computed(() => finalPrice(this.product()));

  constructor() {
    effect(() => {
      const user = this.accountService.currentUser();
      if (user) this.favoritesService.ensureLoaded(user.id);
    });
  }

  addItemToBasket(): void {
    if (!this.accountService.ensureSignedIn('Sign in to start your basket.')) return;

    this.basketService.addItemToBasket(this.product());
    this.toast.success(`${this.product().name} added to your basket`);
  }

  toggleFavorite(): void {
    const product = this.product();
    if (this.isFavorite()) {
      this.favoritesService.removeFavorite(product.id).subscribe({
        next: () => this.toast.success('Removed from favorites')
      });
    } else {
      this.favoritesService.addFavorite(product.id).subscribe({
        next: () => this.toast.success('Added to favorites')
      });
    }
  }

  addToWishlist(): void {
    const wishlistId = this.defaultWishlistId();
    if (!wishlistId) {
      this.toast.warning('Choose a default wishlist on the Wishlists page first.');
      return;
    }

    this.wishlistService.addItemToWishlist(this.product().id, wishlistId).subscribe({
      next: () => this.toast.success('Added to your wishlist')
    });
  }
}

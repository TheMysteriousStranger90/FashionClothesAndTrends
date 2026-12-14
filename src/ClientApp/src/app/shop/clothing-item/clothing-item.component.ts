import { Component, Input, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import {ToastService} from '../../core/services/toast.service';
import { take } from 'rxjs';
import { AccountService } from '../../account/account.service';
import { BasketService } from '../../basket/basket.service';
import { FavoritesService } from '../../favorites/favorites.service';
import { ClothingItem } from '../../shared/models/clothing-item';
import { SharedService } from '../../wishlist/shared.service';
import { WishlistService } from '../../wishlist/wishlist.service';
import { CurrencyPipe } from '@angular/common';
import { MatCard, MatCardImage, MatCardContent } from '@angular/material/card';
import { MatIconButton, MatButton } from '@angular/material/button';
import { MatTooltip } from '@angular/material/tooltip';
import { MatIcon } from '@angular/material/icon';
import { RouterLink } from '@angular/router';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-clothing-item',
    templateUrl: './clothing-item.component.html',
    styleUrls: ['./clothing-item.component.sass'],
    imports: [MatCard, MatCardImage, MatIconButton, MatTooltip, MatIcon, MatButton, RouterLink, MatCardContent, CurrencyPipe]
})
export class ClothingItemComponent implements OnInit {
  private accountService = inject(AccountService);
  private basketService = inject(BasketService);
  private favoritesService = inject(FavoritesService);
  private wishlistService = inject(WishlistService);
  private sharedService = inject(SharedService);
  private toast = inject(ToastService);
  private cdr = inject(ChangeDetectorRef);


  @Input() product?: ClothingItem;
  isFavorite: boolean = false;
  defaultWishlistId: string | null = null;

  ngOnInit(): void {
    // Favourites belong to a signed-in user; asking for them anonymously only produces 401s.
    this.accountService.currentUser$.pipe(take(1)).subscribe(user => {
      if (user && this.product) this.loadFavoriteState(this.product.id);
    });

    this.sharedService.defaultWishlistId$.subscribe({
      next: (id) => {
        this.defaultWishlistId = id;
        this.cdr.markForCheck();
      }
    });
  }

  private loadFavoriteState(productId: string): void {
    this.favoritesService.isFavorite(productId).subscribe(isFav => {
      this.isFavorite = isFav;
      this.cdr.markForCheck();
    });
  }

  addItemToBasket() {
    this.product && this.basketService.addItemToBasket(this.product);
  }

  toggleFavorite() {
    if (!this.product) {
      this.toast.warning('Product is not available.');
      return;
    }

    if (this.isFavorite) {
      this.favoritesService.removeFavorite(this.product.id).subscribe({
        next: () => {
          this.isFavorite = false;
          this.toast.success('Removed from favorites');
          this.cdr.markForCheck();
        },
        error: (error) => {
          console.error(error);
          this.toast.error('Failed to remove from favorites');
        }
      });
    } else {
      this.favoritesService.addFavorite(this.product.id).subscribe({
        next: () => {
          this.isFavorite = true;
          this.toast.success('Added to favorites');
          this.cdr.markForCheck();
        },
        error: (error) => {
          console.error(error);
          this.toast.error('Failed to add to favorites');
        }
      });
    }
  }

  addToWishlist() {
    if (!this.product) {
      this.toast.warning('Product is not available.');
      return;
    }

    this.wishlistService.getWishlistsByUserId().subscribe({
      next: (wishlists) => {
        if (wishlists.length === 0) {
          this.toast.warning('Please create a wishlist first.');
        } else if (!this.defaultWishlistId) {
          this.toast.warning('Please set a default wishlist.');
        } else {
          this.wishlistService.addItemToWishlist(this.product!.id, this.defaultWishlistId!).subscribe({
            next: () => this.toast.success('Item added to wishlist'),
            error: (error) => console.error(error)
          });
        }
      },
      error: (error) => console.error(error)
    });
  }
}

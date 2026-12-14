import {RouterLink} from '@angular/router';
import {PRODUCT_IMAGE_FALLBACK, useFallbackImage} from '../../shop/product-image';
import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {Wishlist} from '../../shared/models/wishlist';
import {WishlistService} from '../wishlist.service';
import {AccountService} from '../../account/account.service';
import {User} from '../../shared/models/user';
import {take} from 'rxjs';
import {SharedService} from '../shared.service';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { MatButton, MatIconButton } from '@angular/material/button';

import { MatIcon } from '@angular/material/icon';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-wishlist',
    templateUrl: './wishlist.component.html',
    styleUrl: './wishlist.component.sass',
    imports: [ReactiveFormsModule, RouterLink, MatFormField, MatLabel, MatInput, MatButton, MatIconButton, MatIcon]
})
export class WishlistComponent implements OnInit {
  private wishlistService = inject(WishlistService);
  private fb = inject(FormBuilder);
  private accountService = inject(AccountService);
  private sharedService = inject(SharedService);
  private cdr = inject(ChangeDetectorRef);

  protected readonly fallbackImage = PRODUCT_IMAGE_FALLBACK;
  protected readonly useFallbackImage = useFallbackImage;
  wishlists: Wishlist[] = [];
  addWishlistForm: FormGroup;
  user: User | undefined;
  defaultWishlistId: string | null = null;

  constructor() {
    this.addWishlistForm = this.fb.group({
      name: ['', Validators.required]
    });

    const user = this.accountService.currentUser();
    if (user) this.user = user;
  }

  ngOnInit(): void {
    if (this.user?.id) {
      this.loadWishlists();
    }

    this.sharedService.defaultWishlistId$.subscribe({
      next: (id) => {
        this.defaultWishlistId = id;
        this.cdr.markForCheck();
      }
    });
  }

  loadWishlists(): void {
    this.wishlistService.getWishlistsByUserId().subscribe({
      next: (wishlists) => {
        this.wishlists = wishlists.map(wishlist => ({
          ...wishlist,
          wishListItems: wishlist.items
        }));

        let currentDefaultWishlistId = this.sharedService.getDefaultWishlistId();

        if (!currentDefaultWishlistId) {
          const defaultWishlist = this.wishlists.find(w => w.name === 'Default');
          currentDefaultWishlistId = defaultWishlist?.id || null;
          this.sharedService.setDefaultWishlistId(currentDefaultWishlistId);
        }

        this.defaultWishlistId = currentDefaultWishlistId;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading wishlists:', error)
    });
  }

  addWishlist(): void {
    if (this.addWishlistForm.invalid || !this.user?.id) {
      return;
    }

    const wishlistName = this.addWishlistForm.value.name;

    this.wishlistService.createWishlist(wishlistName).subscribe(() => {
      this.loadWishlists();

      const currentDefaultWishlistId = this.sharedService.getDefaultWishlistId();
      if (this.defaultWishlistId !== currentDefaultWishlistId) {
        this.defaultWishlistId = currentDefaultWishlistId;
      }

      this.addWishlistForm.reset();
      this.cdr.markForCheck();
    });
  }

  deleteWishlist(wishlistId: string): void {
    this.wishlistService.deleteWishlist(wishlistId).subscribe(() => {
      this.loadWishlists();
    });
  }

  addItemToWishlist(wishlistId: string, clothingItemId: string): void {
    this.wishlistService.addItemToWishlist(clothingItemId, wishlistId).subscribe(() => {
      this.loadWishlists();
    });
  }

  removeItemFromWishlist(wishlistId: string, itemId: string): void {
    this.wishlistService.removeItemFromWishlist(wishlistId, itemId).subscribe(() => {
      this.loadWishlists();
    });
  }

  setDefaultWishlist(wishlistId: string): void {
    this.sharedService.setDefaultWishlistId(wishlistId);
  }
}

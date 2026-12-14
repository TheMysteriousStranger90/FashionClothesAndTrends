import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import {FavoriteItemDto} from '../shared/models/favorite-item';
import {FavoritesService} from './favorites.service';
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent, MatCardSubtitle, MatCardActions } from '@angular/material/card';
import { CurrencyPipe } from '@angular/common';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-favorites',
    templateUrl: './favorites.component.html',
    styleUrls: ['./favorites.component.sass'],
    imports: [MatCard, MatCardHeader, MatCardTitle, MatCardContent, MatCardSubtitle, MatCardActions, MatButton, CurrencyPipe]
})
export class FavoritesComponent implements OnInit {
  private favoritesService = inject(FavoritesService);
  private cdr = inject(ChangeDetectorRef);

  favoriteItems: FavoriteItemDto[] = [];

  ngOnInit(): void {
    this.loadFavorites();
  }

  loadFavorites() {
    this.favoritesService.getFavoritesByUserId().subscribe({
      next: (favorites) => {
        this.favoriteItems = favorites;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading favorites:', error)
    });
  }

  removeFavorite(clothingItemId: string) {
    this.favoritesService.removeFavorite(clothingItemId).subscribe({
      next: () => {
        this.favoriteItems = this.favoriteItems.filter(item => item.clothingItemDtoId !== clothingItemId);
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error removing favorite:', error)
    });
  }
}

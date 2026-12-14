import {ChangeDetectionStrategy, Component, computed, inject, signal} from '@angular/core';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';
import {FavoritesService} from './favorites.service';
import {AccountService} from '../account/account.service';
import {FavoriteItemDto} from '../shared/models/favorite-item';
import {ClothingItemComponent} from '../shop/clothing-item/clothing-item.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-favorites',
  templateUrl: './favorites.component.html',
  styleUrl: './favorites.component.sass',
  imports: [RouterLink, MatButton, ClothingItemComponent]
})
export class FavoritesComponent {
  private readonly favoritesService = inject(FavoritesService);
  private readonly items = signal<FavoriteItemDto[] | undefined>(undefined);

  /** Un-favouriting a card updates the shared id set, so the item leaves this page at once. */
  protected readonly favorites = computed(() => {
    const items = this.items();
    if (!items || !this.favoritesService.favoritesLoaded()) return items;
    const ids = this.favoritesService.favoriteIds();
    return items.filter(item => ids.has(item.clothingItemDtoId));
  });

  constructor() {
    const user = inject(AccountService).currentUser();
    if (user) this.favoritesService.ensureLoaded(user.id);
    this.favoritesService.getFavoritesByUserId().subscribe(items => this.items.set(items));
  }
}
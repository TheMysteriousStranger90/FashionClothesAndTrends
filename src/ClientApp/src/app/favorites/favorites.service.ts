import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { FavoriteItemDto } from '../shared/models/favorite-item';

@Injectable({
  providedIn: 'root'
})
export class FavoritesService {
  private http = inject(HttpClient);
  private readonly ids = signal<ReadonlySet<string>>(new Set());
  private loadedForUserId: string | null = null;
  private readonly loaded = signal(false);

  baseUrl = environment.apiUrl;

  /** Ids of the signed-in user's favourite products; product cards read this instead of asking one by one. */
  readonly favoriteIds = this.ids.asReadonly();
  readonly favoritesLoaded = this.loaded.asReadonly();

  /** Loads the user's favourites once per signed-in user. */
  ensureLoaded(userId: string): void {
    if (this.loadedForUserId === userId) return;
    this.loadedForUserId = userId;
    this.ids.set(new Set());
    this.loaded.set(false);
    this.getFavoritesByUserId().subscribe({
      next: items => {
        this.ids.set(new Set(items.map(item => item.clothingItemDtoId)));
        this.loaded.set(true);
      },
      error: () => this.loadedForUserId = null
    });
  }

  addFavorite(clothingItemId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}favorites/${clothingItemId}`, {}).pipe(
      tap(() => this.ids.update(ids => new Set(ids).add(clothingItemId)))
    );
  }

  removeFavorite(clothingItemId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}favorites/${clothingItemId}`).pipe(
      tap(() => this.ids.update(ids => {
        const next = new Set(ids);
        next.delete(clothingItemId);
        return next;
      }))
    );
  }

  getFavoritesByUserId(): Observable<FavoriteItemDto[]> {
    return this.http.get<FavoriteItemDto[]>(`${this.baseUrl}favorites/user`);
  }

  isFavorite(clothingItemId: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.baseUrl}favorites/${clothingItemId}/isFavorite`);
  }
}
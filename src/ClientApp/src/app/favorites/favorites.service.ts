import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { FavoriteItemDto } from '../shared/models/favorite-item';

@Injectable({
  providedIn: 'root'
})
export class FavoritesService {
  private http = inject(HttpClient);


  baseUrl = environment.apiUrl;

  addFavorite(clothingItemId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}favorites/${clothingItemId}`, {});
  }

  removeFavorite(clothingItemId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}favorites/${clothingItemId}`);
  }

  getFavoritesByUserId(): Observable<FavoriteItemDto[]> {
    return this.http.get<FavoriteItemDto[]>(`${this.baseUrl}favorites/user`);
  }

  isFavorite(clothingItemId: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.baseUrl}favorites/${clothingItemId}/isFavorite`);
  }
}

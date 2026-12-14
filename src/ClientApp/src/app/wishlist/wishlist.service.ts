import {HttpClient} from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import {Observable} from 'rxjs';
import {environment} from '../../environments/environment';
import {Wishlist, WishlistItem} from '../shared/models/wishlist';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {
  private http = inject(HttpClient);


  baseUrl = environment.apiUrl;

  createWishlist(wishlistName: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}wishlist/${wishlistName}`, {});
  }

  getWishlistsByUserId(): Observable<Wishlist[]> {
    return this.http.get<Wishlist[]>(`${this.baseUrl}wishlist/user/`);
  }

  getWishlistByName(wishlistName: string): Observable<Wishlist> {
    return this.http.get<Wishlist>(`${this.baseUrl}wishlist/name/${encodeURIComponent(wishlistName)}`);
  }

  deleteWishlist(wishlistId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}wishlist/${wishlistId}`);
  }

  addItemToWishlist(clothingItemId: string, wishlistId: string): Observable<WishlistItem> {
    return this.http.post<WishlistItem>(`${this.baseUrl}wishlist/${wishlistId}/items/${clothingItemId}`, {});
  }

  removeItemFromWishlist(wishlistId: string, itemId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}wishlist/${wishlistId}/items/${itemId}`);
  }
}

import {Routes} from '@angular/router';

export const WISHLIST_ROUTES: Routes = [
  {path: '', title: 'Wishlists', loadComponent: () => import('./wishlist/wishlist.component').then(m => m.WishlistComponent)}
];
import {Routes} from '@angular/router';

export const SHOP_ROUTES: Routes = [
  {path: '', title: 'Shop', loadComponent: () => import('./shop/shop.component').then(m => m.ShopComponent)},
  {path: ':id', title: 'Product', loadComponent: () => import('./clothing-details/clothing-details.component').then(m => m.ClothingDetailsComponent)},
];

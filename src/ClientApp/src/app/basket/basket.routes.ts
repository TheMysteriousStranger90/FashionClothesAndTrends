import {Routes} from '@angular/router';

export const BASKET_ROUTES: Routes = [
  {path: '', title: 'Basket', loadComponent: () => import('./basket/basket.component').then(m => m.BasketComponent)}
];

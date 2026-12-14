import {Routes} from '@angular/router';

export const CHECKOUT_ROUTES: Routes = [
  {path: '', title: 'Checkout', loadComponent: () => import('./checkout/checkout.component').then(m => m.CheckoutComponent)},
  {path: 'success', title: 'Order placed', loadComponent: () => import('./checkout-success/checkout-success.component').then(m => m.CheckoutSuccessComponent)},
];

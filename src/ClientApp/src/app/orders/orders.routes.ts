import {Routes} from '@angular/router';

export const ORDERS_ROUTES: Routes = [
  {path: '', title: 'My orders', loadComponent: () => import('./orders/orders.component').then(m => m.OrdersComponent)},
  {path: ':id', title: 'Order details', loadComponent: () => import('./order-detailed/order-detailed.component').then(m => m.OrderDetailedComponent)}
];

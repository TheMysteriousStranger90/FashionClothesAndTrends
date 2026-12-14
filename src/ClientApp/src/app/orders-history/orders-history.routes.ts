import {Routes} from '@angular/router';

export const ORDERS_HISTORY_ROUTES: Routes = [
  {path: '', title: 'Order history', loadComponent: () => import('./orders-history/orders-history.component').then(m => m.OrdersHistoryComponent)},
];

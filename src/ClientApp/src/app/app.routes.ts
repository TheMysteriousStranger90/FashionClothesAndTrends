import {Routes} from '@angular/router';
import {authGuard} from './core/guards/auth.guard';
import {adminGuard} from './core/guards/admin.guard';

export const APP_ROUTES: Routes = [
  {path: '', redirectTo: 'home', pathMatch: 'full'},
  {path: 'home', title: 'Home', loadComponent: () => import('./home/home.component').then(m => m.HomeComponent)},
  {path: 'shop', loadChildren: () => import('./shop/shop.routes').then(m => m.SHOP_ROUTES)},
  {path: 'account', loadChildren: () => import('./account/account.routes').then(m => m.ACCOUNT_ROUTES)},
  {
    path: '',
    runGuardsAndResolvers: 'always',
    canActivate: [authGuard],
    children: [
      {path: 'basket', loadChildren: () => import('./basket/basket.routes').then(m => m.BASKET_ROUTES)},
      {path: 'checkout', loadChildren: () => import('./checkout/checkout.routes').then(m => m.CHECKOUT_ROUTES)},
      {
        path: 'favorites',
        title: 'Favorites',
        loadComponent: () => import('./favorites/favorites.component').then(m => m.FavoritesComponent)
      },
      {path: 'wishlist', loadChildren: () => import('./wishlist/wishlist.routes').then(m => m.WISHLIST_ROUTES)},
      {
        path: 'notifications',
        title: 'Notifications',
        loadComponent: () => import('./notifications/notifications.component').then(m => m.NotificationsComponent)
      },
      {path: 'orders', loadChildren: () => import('./orders/orders.routes').then(m => m.ORDERS_ROUTES)},
      {
        path: 'orders-history',
        loadChildren: () => import('./orders-history/orders-history.routes').then(m => m.ORDERS_HISTORY_ROUTES)
      },
      {
        path: 'user-editor',
        title: 'My profile',
        loadComponent: () => import('./users/user-editor/user-editor.component').then(m => m.UserEditorComponent)
      },
      {
        path: 'admin',
        canActivate: [adminGuard],
        loadChildren: () => import('./admin/admin.routes').then(m => m.ADMIN_ROUTES)
      }
    ]
  },
  {path: '**', title: 'Page not found', loadComponent: () => import('./core/not-found/not-found.component').then(m => m.NotFoundComponent)}
];

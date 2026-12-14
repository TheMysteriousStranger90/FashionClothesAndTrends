import {Routes} from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./admin-layout/admin-layout.component').then(m => m.AdminLayoutComponent),
    children: [
      {path: '', pathMatch: 'full', redirectTo: 'admin-panel'},
      {path: 'admin-panel', title: 'Admin', loadComponent: () => import('./admin-panel/admin-panel.component').then(m => m.AdminPanelComponent)},
      {path: 'user-management', title: 'Users', loadComponent: () => import('./user-management/user-management.component').then(m => m.UserManagementComponent)},
      {path: 'create-coupon', title: 'New coupon', loadComponent: () => import('./create-coupon/create-coupon.component').then(m => m.CreateCouponComponent)},
      {path: 'apply-coupon', title: 'Apply coupon', loadComponent: () => import('./apply-coupon/apply-coupon.component').then(m => m.ApplyCouponComponent)},
      {path: 'create-brand', title: 'New brand', loadComponent: () => import('./create-brand/create-brand.component').then(m => m.CreateBrandComponent)},
      {path: 'create-clothing-item', title: 'New product', loadComponent: () => import('./create-clothing-item/create-clothing-item.component').then(m => m.CreateClothingItemComponent)},
      {path: 'add-photo-to-clothing-item', title: 'Product photos', loadComponent: () => import('./add-photo-to-clothing-item/add-photo-to-clothing-item.component').then(m => m.AddPhotoToClothingItemComponent)},
      {path: 'edit-order', title: 'Edit order', loadComponent: () => import('./edit-order/edit-order.component').then(m => m.EditOrderComponent)},
    ]
  }
];

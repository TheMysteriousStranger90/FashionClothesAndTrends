export interface AdminSection {
  path: string;
  label: string;
  description: string;
}

/** One list drives both the admin side navigation and the overview page. */
export const ADMIN_SECTIONS: AdminSection[] = [
  {path: 'edit-order', label: 'Orders', description: 'Change an order’s address, delivery method or status.'},
  {path: 'create-clothing-item', label: 'Products', description: 'Add products to the catalog or remove them.'},
  {path: 'add-photo-to-clothing-item', label: 'Product photos', description: 'Upload photos and choose the main one.'},
  {path: 'create-brand', label: 'Brands', description: 'Add the houses products belong to.'},
  {path: 'create-coupon', label: 'Coupons', description: 'Create discount codes with an expiry date.'},
  {path: 'apply-coupon', label: 'Apply a discount', description: 'Put a coupon on a product; wishlist owners are notified.'},
  {path: 'user-management', label: 'Users and roles', description: 'Grant or remove the Administrator role.'}
];
/** Navigation shared by the header, the mobile menu and the footer, so the three never drift apart. */
export interface NavLink {
  label: string;
  path: string;
  icon: string;
}

export const PRIMARY_LINKS: NavLink[] = [
  {label: 'Shop', path: '/shop', icon: 'storefront'}
];

export const ACCOUNT_LINKS: NavLink[] = [
  {label: 'Profile', path: '/user-editor', icon: 'person'},
  {label: 'Orders', path: '/orders', icon: 'receipt_long'},
  {label: 'Order history', path: '/orders-history', icon: 'history'},
  {label: 'Wishlists', path: '/wishlist', icon: 'bookmarks'},
  {label: 'Favorites', path: '/favorites', icon: 'favorite'}
];

import {ClothingItem} from '../shared/models/clothing-item';

export function hasDiscount(item: Pick<ClothingItem, 'discount'>): boolean {
  return item.discount !== null && item.discount > 0;
}

/** Mirrors ClothingItem.GetFinalPrice() on the server, which is what the basket and payment charge. */
export function finalPrice(item: Pick<ClothingItem, 'price' | 'discount'>): number {
  if (!hasDiscount(item)) return item.price;
  return Math.round(item.price * (100 - item.discount!)) / 100;
}

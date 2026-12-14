export const PRODUCT_IMAGE_FALLBACK = 'assets/images/image-not-available.png';

/** Product photos are hot-linked from brand sites; swap a broken one for the placeholder instead of an empty frame. */
export function useFallbackImage(event: Event): void {
  const image = event.target as HTMLImageElement;
  if (!image.src.endsWith(PRODUCT_IMAGE_FALLBACK)) image.src = PRODUCT_IMAGE_FALLBACK;
}
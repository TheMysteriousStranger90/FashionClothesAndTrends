import {finalPrice, hasDiscount} from './pricing';

describe('pricing', () => {
  it('charges the full price when there is no discount', () => {
    expect(hasDiscount({discount: null})).toBe(false);
    expect(finalPrice({price: 120, discount: null})).toBe(120);
  });

  it('applies the discount and rounds to cents', () => {
    expect(hasDiscount({discount: 15})).toBe(true);
    expect(finalPrice({price: 99.99, discount: 15})).toBe(84.99);
  });

  it('treats a zero discount as no discount', () => {
    expect(hasDiscount({discount: 0})).toBe(false);
  });
});
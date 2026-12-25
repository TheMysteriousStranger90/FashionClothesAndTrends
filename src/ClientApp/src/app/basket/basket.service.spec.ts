import { TestBed } from '@angular/core/testing';
import { HttpTestingController } from '@angular/common/http/testing';
import { testProviders } from '../../testing/test-providers';
import { Basket, BasketItem } from '../shared/models/basket';
import { DeliveryMethod } from '../shared/models/delivery-method';
import { BasketService } from './basket.service';

describe('BasketService', () => {
  let service: BasketService;
  let backend: HttpTestingController;

  const coat: BasketItem = {
    id: 'coat', clothingName: 'Coat', price: 100, quantity: 2, pictureUrl: '', brand: 'B', discount: 25
  };

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [...testProviders] });
    service = TestBed.inject(BasketService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  /** Answers the basket POST the way the API does: it echoes the saved basket. */
  function flushSave(): Basket {
    const request = backend.expectOne(r => r.method === 'POST' && r.url.endsWith('basket'));
    const sent = request.request.body as Basket;
    request.flush(sent);
    return sent;
  }

  it('totals discounted lines', () => {
    service.addItemToBasket(coat, 2);
    flushSave();

    expect(service.totals()).toEqual({ subtotal: 150, shipping: 0, total: 150 });
  });

  it('stores the delivery method on the basket and adds its price to the total', () => {
    service.addItemToBasket(coat, 2);
    flushSave();
    const delivery = { id: 'ups', price: 5.99, shortName: 'UPS' } as DeliveryMethod;

    service.setShippingPrice(delivery);
    const saved = flushSave();

    expect(saved.deliveryMethodId).toBe('ups');
    expect(saved.shippingPrice).toBe(5.99);
    expect(service.totals()?.total).toBeCloseTo(155.99, 2);
  });

  it('creates the basket with a random id remembered in local storage', () => {
    service.addItemToBasket(coat);
    const saved = flushSave();

    expect(saved.id).toMatch(/^[0-9a-f-]{36}$/);
    expect(localStorage.getItem('basket_id')).toBe(saved.id);
  });

  it('increments the quantity when the same product is added again', () => {
    service.addItemToBasket(coat, 1);
    flushSave();
    service.addItemToBasket(coat, 2);
    const saved = flushSave();

    expect(saved.items).toHaveLength(1);
    expect(saved.items[0].quantity).toBe(3);
    expect(service.itemCount()).toBe(3);
  });

  it('counts every fast click, sending one save at a time', () => {
    service.addItemToBasket(coat, 1);
    service.addItemToBasket(coat, 1);
    service.addItemToBasket(coat, 1);

    expect(service.itemCount()).toBe(3);
    expect(flushSave().items[0].quantity).toBe(1);
    expect(service.itemCount()).toBe(3);
    expect(flushSave().items[0].quantity).toBe(2);
    expect(flushSave().items[0].quantity).toBe(3);
    expect(service.itemCount()).toBe(3);
  });

  it('goes back to the last saved basket when a save fails', () => {
    service.addItemToBasket(coat, 1);
    flushSave();

    service.addItemToBasket(coat, 4);
    backend.expectOne(r => r.method === 'POST').flush(null, { status: 500, statusText: 'Server Error' });

    expect(service.itemCount()).toBe(1);
  });

  it('ignores a save that is answered after signing out', () => {
    service.addItemToBasket(coat, 1);
    const pending = backend.expectOne(r => r.method === 'POST');

    service.deleteLocalBasket();
    pending.flush(pending.request.body);

    expect(service.basket()).toBeNull();
  });

  it('deletes the basket when its last item is removed', () => {
    service.addItemToBasket(coat, 1);
    const saved = flushSave();

    service.removeItemFromBasket(coat.id, 1);
    backend.expectOne(r => r.method === 'DELETE' && r.params.get('id') === saved.id).flush(null);

    expect(service.basket()).toBeNull();
    expect(localStorage.getItem('basket_id')).toBeNull();
  });
});

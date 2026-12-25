import {Injectable, computed, inject, signal} from '@angular/core';
import {toObservable} from '@angular/core/rxjs-interop';
import {HttpClient, HttpParams} from '@angular/common/http';
import {EMPTY, Observable, Subject, catchError, concatMap, tap} from 'rxjs';
import {Basket, BasketItem, BasketTotals} from '../shared/models/basket';
import {environment} from '../../environments/environment';
import {DeliveryMethod} from '../shared/models/delivery-method';
import {ClothingItem} from '../shared/models/clothing-item';

const BASKET_ID_KEY = 'basket_id';

/** Unit price after the item's discount, rounded to cents like the server does. */
export function finalUnitPrice(item: Pick<BasketItem, 'price' | 'discount'>): number {
  const price = item.discount ? item.price * (100 - item.discount) / 100 : item.price;
  return Math.round(price * 100) / 100;
}

@Injectable({providedIn: 'root'})
export class BasketService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  /** What the page shows: changes appear here at once, before the server has answered. */
  private readonly basketState = signal<Basket | null>(null);
  /** The last basket the server confirmed; shown again if a save fails. */
  private savedBasket: Basket | null = null;
  private readonly requests = new Subject<Observable<unknown>>();
  private pendingSaves = 0;

  readonly basket = this.basketState.asReadonly();
  readonly itemCount = computed(() => this.basket()?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0);
  readonly totals = computed<BasketTotals | null>(() => {
    const basket = this.basket();
    if (!basket) return null;

    const subtotal = basket.items.reduce((sum, item) => sum + finalUnitPrice(item) * item.quantity, 0);
    const shipping = basket.shippingPrice ?? 0;
    return {subtotal, shipping, total: subtotal + shipping};
  });

  constructor() {
    // One request at a time, in click order, so an older basket can never overwrite a newer one.
    this.requests.pipe(concatMap(request => request)).subscribe();
  }

  /** Observable views for templates that still use the async pipe. */
  readonly basketSource$ = toObservable(this.basket);
  readonly basketTotalSource$ = toObservable(this.totals);

  loadFromStorage(): void {
    const basketId = localStorage.getItem(BASKET_ID_KEY);
    if (!basketId) return;

    this.http.get<Basket>(this.baseUrl + 'basket', {params: new HttpParams().set('id', basketId)})
      .subscribe(basket => this.confirm(basket));
  }

  createPaymentIntent(): Observable<Basket> {
    return this.http.post<Basket>(this.baseUrl + 'payments/' + this.basket()?.id, {}).pipe(
      tap(basket => this.confirm(basket))
    );
  }

  /** Stores the chosen delivery method on the basket, so the server charges the same shipping it orders. */
  setShippingPrice(deliveryMethod: DeliveryMethod): void {
    const basket = this.basket();
    if (!basket) return;
    this.save({...basket, deliveryMethodId: deliveryMethod.id, shippingPrice: deliveryMethod.price});
  }

  getCurrentBasketValue(): Basket | null {
    return this.basket();
  }

  addItemToBasket(item: ClothingItem | BasketItem, quantity = 1): void {
    const line = this.isProduct(item) ? this.toBasketItem(item) : item;
    const basket = this.basket() ?? this.createBasket();
    const existing = basket.items.find(x => x.id === line.id);
    const items = existing
      ? basket.items.map(x => x.id === line.id ? {...x, quantity: x.quantity + quantity} : x)
      : [...basket.items, {...line, quantity}];

    this.save({...basket, items});
  }

  removeItemFromBasket(id: string, quantity = 1): void {
    const basket = this.basket();
    if (!basket) return;

    const items = basket.items
      .map(x => x.id === id ? {...x, quantity: x.quantity - quantity} : x)
      .filter(x => x.quantity > 0);

    if (items.length > 0) this.save({...basket, items});
    else this.deleteBasket(basket);
  }

  deleteBasket(basket: Basket): void {
    this.deleteLocalBasket();
    this.requests.next(this.http.delete(this.baseUrl + 'basket', {params: new HttpParams().set('id', basket.id)}).pipe(
      // The error interceptor has shown it; an abandoned basket expires on the server by itself.
      catchError(() => EMPTY)
    ));
  }

  deleteLocalBasket(): void {
    this.confirm(null);
    localStorage.removeItem(BASKET_ID_KEY);
  }

  isBasketEmpty(): boolean {
    return this.itemCount() === 0;
  }

  private save(basket: Basket): void {
    this.basketState.set(basket);
    this.pendingSaves++;
    this.requests.next(this.http.post<Basket>(this.baseUrl + 'basket', basket).pipe(
      tap(saved => this.finishSave(basket, saved)),
      catchError(() => {
        this.finishSave(basket, null);
        return EMPTY;
      })
    ));
  }

  private finishSave(sent: Basket, saved: Basket | null): void {
    this.pendingSaves--;
    // The basket was paid for, emptied or signed out of while this save was on its way.
    if (localStorage.getItem(BASKET_ID_KEY) !== sent.id) return;

    if (saved) this.savedBasket = saved;
    // Later clicks are still queued: keep showing them.
    if (this.pendingSaves === 0) this.basketState.set(this.savedBasket);
  }

  private confirm(basket: Basket | null): void {
    this.savedBasket = basket;
    this.basketState.set(basket);
  }

  private createBasket(): Basket {
    const basket = new Basket();
    localStorage.setItem(BASKET_ID_KEY, basket.id);
    return basket;
  }

  private toBasketItem(item: ClothingItem): BasketItem {
    return {
      id: item.id,
      clothingName: item.name,
      price: item.price,
      quantity: 0,
      pictureUrl: item.pictureUrl,
      brand: item.brand,
      discount: item.discount
    };
  }

  private isProduct(item: ClothingItem | BasketItem): item is ClothingItem {
    return (item as ClothingItem).name !== undefined;
  }
}

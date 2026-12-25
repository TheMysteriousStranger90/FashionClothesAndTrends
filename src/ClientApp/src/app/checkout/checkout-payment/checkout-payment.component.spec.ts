import {ComponentFixture, TestBed} from '@angular/core/testing';
import {FormBuilder} from '@angular/forms';
import {HttpTestingController} from '@angular/common/http/testing';
import {CdkStepper} from '@angular/cdk/stepper';
import {testProviders} from '../../../testing/test-providers';
import {BasketService} from '../../basket/basket.service';
import {ToastService} from '../../core/services/toast.service';
import {Basket} from '../../shared/models/basket';
import {createCheckoutForm} from '../checkout-form';
import {CheckoutPaymentComponent} from './checkout-payment.component';

type CardField = 'cardNumber' | 'cardExpiry' | 'cardCvc';
type ChangeHandler = (event: {complete: boolean; error?: {message: string}}) => void;

const PAY = 'Pay and place order';
const BUSY = 'Placing your order…';

describe('CheckoutPaymentComponent', () => {
  const cardFields = new Map<CardField, ChangeHandler>();
  const confirmCardPayment = vi.fn();
  const toast = {error: vi.fn()};
  let basket: Basket | null;
  let fixture: ComponentFixture<CheckoutPaymentComponent>;
  let http: HttpTestingController;

  beforeEach(async () => {
    vi.resetAllMocks();
    cardFields.clear();
    basket = Object.assign(new Basket(), {clientSecret: 'pi_1_secret'});

    TestBed.configureTestingModule({
      imports: [CheckoutPaymentComponent],
      providers: [
        ...testProviders,
        // Step buttons (matStepperNext/Previous) need the parent stepper.
        {provide: CdkStepper, useValue: {next: () => undefined, previous: () => undefined}},
        {provide: BasketService, useValue: {getCurrentBasketValue: () => basket, deleteBasket: vi.fn()}},
        {provide: ToastService, useValue: toast}
      ]
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CheckoutPaymentComponent);
    const form = createCheckoutForm(TestBed.inject(FormBuilder));
    form.patchValue({deliveryForm: {deliveryMethod: 'ups'}, paymentForm: {nameOnCard: 'B. Uyer'}});
    fixture.componentRef.setInput('checkoutForm', form);

    serveFakeStripeJs();
    await vi.waitFor(() => expect(cardFields.size).toBe(3));
  });

  // Rendering is left to Angular's scheduler: a manual detectChanges() would hide state it doesn't notice.
  it('enables the pay button once every card field is complete', async () => {
    await vi.waitFor(() => expect(payButton().disabled).toBe(true));

    completeCard();

    await vi.waitFor(() => expect(payButton().disabled).toBe(false));
  });

  it('shows the message of an invalid card field', async () => {
    cardFields.get('cardNumber')!({complete: false, error: {message: 'Your card number is invalid.'}});

    await vi.waitFor(() =>
      expect(element().querySelector('[role=alert]')?.textContent).toContain('Your card number is invalid.'));
  });

  it('shows the busy label while the order is being placed', async () => {
    await clickPay();

    await vi.waitFor(() => expect(payButton().textContent).toContain(BUSY));
    expect(payButton().disabled).toBe(true);
  });

  it('re-enables the pay button after a declined card', async () => {
    confirmCardPayment.mockResolvedValue({error: {message: 'Your card was declined.'}});
    await clickPay();
    await vi.waitFor(() => expect(payButton().textContent).toContain(BUSY));

    http.expectOne(request => request.url.endsWith('orders')).flush({id: 'order-1'});

    await vi.waitFor(() => expect(toast.error).toHaveBeenCalledWith('Your card was declined.'));
    await vi.waitFor(() => expect(payButton().textContent).toContain(PAY));
    expect(payButton().disabled).toBe(false);
  });

  it('re-enables the pay button when the basket is gone', async () => {
    basket = null;

    await clickPay();

    await vi.waitFor(() => expect(toast.error).toHaveBeenCalledWith('Your basket is empty.'));
    await vi.waitFor(() => expect(payButton().textContent).toContain(PAY));
    expect(payButton().disabled).toBe(false);
  });

  const element = () => fixture.nativeElement as HTMLElement;
  const payButton = () => element().querySelector<HTMLButtonElement>('.payment__submit')!;

  function completeCard(): void {
    cardFields.forEach(change => change({complete: true}));
  }

  async function clickPay(): Promise<void> {
    completeCard();
    await vi.waitFor(() => expect(payButton().disabled).toBe(false));
    payButton().click();
  }

  /** loadStripe() adds a script tag and reads window.Stripe once it loads; jsdom never fetches the script. */
  function serveFakeStripeJs(): void {
    const elements = {
      create: (type: CardField) => ({
        mount: () => undefined,
        on: (_: 'change', handler: ChangeHandler) => cardFields.set(type, handler)
      })
    };
    const stripe = Object.assign(() => ({elements: () => elements, confirmCardPayment}), {version: 'dahlia'});
    Object.assign(window, {Stripe: stripe});
    document.querySelector('script[src^="https://js.stripe.com"]')?.dispatchEvent(new Event('load'));
  }
});

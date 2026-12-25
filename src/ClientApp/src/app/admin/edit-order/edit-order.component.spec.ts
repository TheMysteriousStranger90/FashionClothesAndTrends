import {ComponentFixture, TestBed} from '@angular/core/testing';
import {HttpTestingController} from '@angular/common/http/testing';
import {testProviders} from '../../../testing/test-providers';
import {Order} from '../../shared/models/order';
import {EditOrderComponent} from './edit-order.component';

describe('EditOrderComponent', () => {
  const address = {
    firstName: 'Olha', lastName: 'Bondar', addressLine: '1 Main St', city: 'Kyiv', state: 'Kyiv',
    postalCode: '01001', country: 'Ukraine'
  };
  const order: Order = {
    id: 'aa87eaad-6297', buyerEmail: 'buyer@example.com', orderDate: new Date(2026, 11, 25), shipToAddress: address,
    deliveryMethod: 'UPS1', shippingPrice: 10, subtotal: 900, total: 910, status: 'PaymentReceived',
    orderItems: [{clothingItemId: 'p1', clothingItemName: 'Belt', pictureUrl: '', price: 450, quantity: 2}]
  };
  const methods = [
    {id: 'fast', shortName: 'UPS1', deliveryTime: '1-2 Days', description: '', price: 10},
    {id: 'free', shortName: 'FREE', deliveryTime: '1-2 Weeks', description: '', price: 0}
  ];

  let fixture: ComponentFixture<EditOrderComponent>;
  let backend: HttpTestingController;

  async function openEditor(status: string): Promise<void> {
    TestBed.configureTestingModule({imports: [EditOrderComponent], providers: [...testProviders]});
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(EditOrderComponent);
    // Rendered by Angular's scheduler, so a missed update would show here.
    await vi.waitFor(() => backend.expectOne(r => r.url.endsWith('orders/all')).flush([{...order, status}]));
    backend.expectOne(r => r.url.endsWith('orders/delivery-methods')).flush([...methods]);
    await vi.waitFor(() => expect(button('Edit')).toBeTruthy());
    button('Edit')!.click();
    await vi.waitFor(() => expect(editor()).toBeTruthy());
  }

  afterEach(() => backend.verify());

  it('shows the payment status and the amounts as text, not as fields', async () => {
    await openEditor('PaymentReceived');

    const labels = [...editor()!.querySelectorAll('mat-label')].map(label => label.textContent);

    expect(labels).not.toContain('Status');
    expect(labels.some(label => label?.includes('Subtotal'))).toBe(false);
    expect(editor()!.querySelector('app-order-status')?.textContent).toContain('Paid');
    expect(footer()).toEqual(['Subtotal $900.00', 'Delivery $10.00', 'Total $910.00']);
  });

  it('sends only what the API changes: the address and the delivery method', async () => {
    await openEditor('Pending');

    const city = [...editor()!.querySelectorAll('mat-form-field')]
      .find(field => field.querySelector('mat-label')?.textContent === 'City')!.querySelector('input')!;
    city.value = 'Lviv';
    city.dispatchEvent(new Event('input'));

    button('Save changes')!.click();

    const request = backend.expectOne(r => r.method === 'PUT' && r.url.endsWith('orders/aa87eaad-6297'));
    expect(request.request.body).toEqual({deliveryMethodId: 'fast', shipToAddress: {...address, city: 'Lviv'}});
    request.flush(null);
    backend.expectOne(r => r.url.endsWith('orders/all')).flush([order]);
    await vi.waitFor(() => expect(editor()).toBeNull());
  });

  it('shows what the order will cost with another delivery method', async () => {
    await openEditor('Pending');

    fixture.componentInstance.editOrderForm.patchValue({deliveryMethodId: 'free'});

    await vi.waitFor(() => expect(footer()).toEqual(['Subtotal $900.00', 'Delivery $0.00', 'Total $900.00']));
  });

  it('locks the delivery of a paid order and still saves its address', async () => {
    await openEditor('PaymentReceived');

    expect(delivery().getAttribute('aria-disabled')).toBe('true');
    expect(editor()!.textContent).toContain('Fixed once the order is paid');
    expect(footer()).toEqual(['Subtotal $900.00', 'Delivery $10.00', 'Total $910.00']);

    button('Save changes')!.click();

    const request = backend.expectOne(r => r.method === 'PUT');
    expect(request.request.body).toEqual({shipToAddress: address});
    request.flush(null);
    backend.expectOne(r => r.url.endsWith('orders/all')).flush([order]);
  });

  it.each(['Pending', 'PaymentFailed'])('lets the delivery change while the order is %s', async status => {
    await openEditor(status);

    expect(delivery().getAttribute('aria-disabled')).toBe('false');
    expect(editor()!.textContent).not.toContain('Fixed once the order is paid');
  });

  const delivery = () => editor()!.querySelector('mat-select')!;
  const element = () => fixture.nativeElement as HTMLElement;
  const editor = () => element().querySelector('section[aria-labelledby=edit-title]');
  const button = (text: string) => [...element().querySelectorAll('button')].find(b => b.textContent?.includes(text));
  const footer = () => [...editor()!.querySelectorAll('tfoot tr')]
    .map(row => [...row.children].map(cell => cell.textContent?.trim()).join(' '));
});

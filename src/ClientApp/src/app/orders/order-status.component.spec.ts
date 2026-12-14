import {TestBed} from '@angular/core/testing';
import {OrderStatusComponent} from './order-status.component';

describe('OrderStatusComponent', () => {
  function render(status: string): HTMLElement {
    const fixture = TestBed.createComponent(OrderStatusComponent);
    fixture.componentRef.setInput('status', status);
    fixture.detectChanges();
    return fixture.nativeElement.querySelector('.status');
  }

  it('shows the order status in words a buyer understands', () => {
    expect(render('PaymentReceived').textContent).toBe('Paid');
    expect(render('Pending').textContent).toBe('Awaiting payment');
  });

  it('marks failed payments as an error', () => {
    expect(render('PaymentFailed').classList).toContain('status--danger');
  });

  it('falls back to the raw value for an unknown status', () => {
    expect(render('Shipped').textContent).toBe('Shipped');
  });
});
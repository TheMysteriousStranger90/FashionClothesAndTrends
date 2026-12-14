import {ChangeDetectionStrategy, Component, computed, input} from '@angular/core';

const STATUSES: Record<string, {label: string; tone: 'neutral' | 'success' | 'danger'}> = {
  Pending: {label: 'Awaiting payment', tone: 'neutral'},
  PaymentReceived: {label: 'Paid', tone: 'success'},
  PaymentFailed: {label: 'Payment failed', tone: 'danger'}
};

/** The order status as a short label, in words a buyer understands rather than the enum name. */
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-order-status',
  template: `<span class="status" [class]="'status status--' + info().tone">{{ info().label }}</span>`,
  styleUrl: './order-status.component.sass'
})
export class OrderStatusComponent {
  readonly status = input.required<string>();
  protected readonly info = computed(() => STATUSES[this.status()] ?? {label: this.status(), tone: 'neutral'});
}
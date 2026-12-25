import { Component, OnInit, ChangeDetectionStrategy, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {ToastService} from '../../core/services/toast.service';
import {CheckoutService} from '../../checkout/checkout.service';
import {OrdersService} from '../../orders/orders.service';
import {DeliveryMethod} from '../../shared/models/delivery-method';
import {Order, OrderUpdate} from '../../shared/models/order';
import { MatSelect, MatOption } from '@angular/material/select';
import { OrderStatusComponent } from '../../orders/order-status.component';
import { MatButton } from '@angular/material/button';
import { CurrencyPipe, DatePipe, SlicePipe } from '@angular/common';
import { MatFormField, MatHint, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-edit-order',
    templateUrl: './edit-order.component.html',
    styleUrls: ['./edit-order.component.sass'],
    imports: [ReactiveFormsModule, MatButton, MatFormField, MatHint, MatLabel, MatError, MatInput, MatSelect, MatOption, OrderStatusComponent, CurrencyPipe, DatePipe, SlicePipe]
})
export class EditOrderComponent implements OnInit {
  private ordersService = inject(OrdersService);
  private fb = inject(FormBuilder);
  private checkoutService = inject(CheckoutService);
  private toast = inject(ToastService);

  readonly orders = signal<Order[]>([]);
  readonly selectedOrder = signal<Order | null>(null);
  readonly deliveryMethods = signal<DeliveryMethod[]>([]);

  /** Only what an administrator may change. The status comes from Stripe, the amounts from what was bought. */
  readonly editOrderForm: FormGroup = this.fb.group({
    deliveryMethodId: ['', Validators.required],
    shipToAddress: this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      country: ['', Validators.required],
      city: ['', Validators.required],
      state: ['', Validators.required],
      addressLine: ['', Validators.required],
      postalCode: ['', Validators.required]
    })
  });

  private readonly deliveryMethodId = toSignal<string>(this.editOrderForm.get('deliveryMethodId')!.valueChanges);
  /** The price of the delivery chosen in the form, so the total shows the effect before saving. */
  protected readonly deliveryPrice = computed(() =>
    this.deliveryMethods().find(method => method.id === this.deliveryMethodId())?.price
    ?? this.selectedOrder()?.shippingPrice ?? 0);

  protected readonly addressFields = [
    {name: 'firstName', label: 'First name', wide: false},
    {name: 'lastName', label: 'Last name', wide: false},
    {name: 'addressLine', label: 'Street address', wide: true},
    {name: 'city', label: 'City', wide: false},
    {name: 'state', label: 'State or region', wide: false},
    {name: 'postalCode', label: 'Postal code', wide: false},
    {name: 'country', label: 'Country', wide: false}
  ];

  ngOnInit(): void {
    this.loadAllOrders();
    this.checkoutService.getDeliveryMethods().subscribe(methods => this.deliveryMethods.set(methods));
  }

  loadAllOrders(): void {
    this.ordersService.getAllOrders().subscribe(orders => this.orders.set(orders));
  }

  selectOrder(order: Order): void {
    this.selectedOrder.set(order);
    this.editOrderForm.reset({
      shipToAddress: order.shipToAddress,
      deliveryMethodId: this.deliveryMethods().find(method => method.shortName === order.deliveryMethod)?.id ?? ''
    });

    // A disabled control is left out of the form's value, so the API gets the address alone.
    const delivery = this.editOrderForm.get('deliveryMethodId')!;
    if (this.isPaid(order)) delivery.disable({emitEvent: false});
    else delivery.enable({emitEvent: false});
  }

  /** The buyer has paid for this delivery; the API refuses to change it. */
  protected isPaid(order: Order): boolean {
    return order.status === 'PaymentReceived';
  }

  updateOrder(): void {
    const order = this.selectedOrder();
    if (!order || this.editOrderForm.invalid) return;

    this.ordersService.updateUserOrder(order.id, this.editOrderForm.value as OrderUpdate).subscribe(() => {
      this.toast.success('Order updated successfully');
      this.loadAllOrders();
      this.selectedOrder.set(null);
    });
  }

  cancelEdit(): void {
    this.selectedOrder.set(null);
  }
}

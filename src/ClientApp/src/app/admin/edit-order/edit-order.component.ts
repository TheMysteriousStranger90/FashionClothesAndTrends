import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {ToastService} from '../../core/services/toast.service';
import {CheckoutService} from '../../checkout/checkout.service';
import {OrdersService} from '../../orders/orders.service';
import {DeliveryMethod} from '../../shared/models/delivery-method';
import {Order, OrderItem, OrderUpdate} from '../../shared/models/order';
import { MatSelect, MatOption } from '@angular/material/select';
import { OrderStatusComponent } from '../../orders/order-status.component';
import { MatButton } from '@angular/material/button';
import { CurrencyPipe, DatePipe, SlicePipe } from '@angular/common';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-edit-order',
    templateUrl: './edit-order.component.html',
    styleUrls: ['./edit-order.component.sass'],
    imports: [ReactiveFormsModule, MatButton, MatFormField, MatLabel, MatError, MatInput, MatSelect, MatOption, OrderStatusComponent, CurrencyPipe, DatePipe, SlicePipe]
})
export class EditOrderComponent implements OnInit {
  private ordersService = inject(OrdersService);
  private fb = inject(FormBuilder);
  private checkoutService = inject(CheckoutService);
  private toast = inject(ToastService);
  // Rewritten with signals in the admin redesign; until then async results must mark the view dirty.
  private cdr = inject(ChangeDetectorRef);

  orders: Order[] = [];
  selectedOrder: Order | null = null;
  editOrderForm: FormGroup;
  protected readonly statuses = [
    {value: 'Pending', label: 'Awaiting payment'},
    {value: 'PaymentReceived', label: 'Paid'},
    {value: 'PaymentFailed', label: 'Payment failed'}
  ];
  protected readonly addressFields = [
    {name: 'firstName', label: 'First name', wide: false},
    {name: 'lastName', label: 'Last name', wide: false},
    {name: 'addressLine', label: 'Street address', wide: true},
    {name: 'city', label: 'City', wide: false},
    {name: 'state', label: 'State or region', wide: false},
    {name: 'postalCode', label: 'Postal code', wide: false},
    {name: 'country', label: 'Country', wide: false}
  ];
  deliveryMethods: DeliveryMethod[] = [];
  initialSubtotal: number = 0

  constructor() {
    this.editOrderForm = this.fb.group({
      deliveryMethodId: ['', Validators.required],
      shipToAddress: this.fb.group({
        firstName: ['', Validators.required],
        lastName: ['', Validators.required],
        country: ['', Validators.required],
        city: ['', Validators.required],
        state: ['', Validators.required],
        addressLine: ['', Validators.required],
        postalCode: ['', Validators.required]
      }),
      orderItems: this.fb.array([]),
      status: ['', Validators.required],
      subtotal: [0, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadAllOrders();
    this.loadDeliveryMethods();
  }

  loadAllOrders(): void {
    this.ordersService.getAllOrders().subscribe({
      next: (orders) => {
        this.orders = orders;
        this.cdr.markForCheck();
      }
    });

    this.editOrderForm.get('deliveryMethodId')!.valueChanges.subscribe(() => {
      this.updateSubtotal();
    });
  }

  updateSubtotal(): void {
    const orderItems = this.orderItems.controls;
    let subtotal = 0;

    orderItems.forEach((item) => {
      const price = item.get('price')!.value;
      const quantity = item.get('quantity')!.value;
      if (price && quantity) {
        subtotal += price * quantity;
      }
    });

    const selectedDeliveryMethodId = this.editOrderForm.get('deliveryMethodId')!.value;
    const selectedDeliveryMethod = this.deliveryMethods.find(
      (method) => method.id === selectedDeliveryMethodId
    );

    if (selectedDeliveryMethod) {
      subtotal += selectedDeliveryMethod.price;
    }

    this.editOrderForm.get('subtotal')!.setValue(subtotal, { emitEvent: false });
  }

  get orderItems(): FormArray {
    return this.editOrderForm.get('orderItems') as FormArray;
  }

  loadDeliveryMethods(): void {
    this.checkoutService.getDeliveryMethods().subscribe({
      next: (methods) => {
        this.deliveryMethods = methods;
        this.cdr.markForCheck();
      }
    });
  }

  selectOrder(order: Order): void {
    this.selectedOrder = order;
    const deliveryMethod = this.deliveryMethods.find(dm => dm.shortName === order.deliveryMethod);
    const deliveryMethodId = deliveryMethod ? deliveryMethod.id : '';

    this.initialSubtotal = order.subtotal;

    this.editOrderForm.patchValue({
      ...order,
      deliveryMethodId
    });

    this.setOrderItems(order.orderItems);
  }

  setOrderItems(orderItems: OrderItem[]): void {
    const orderItemsFormArray = this.editOrderForm.get('orderItems') as FormArray;

    while (orderItemsFormArray.length) {
      orderItemsFormArray.removeAt(0);
    }

    orderItems.forEach((item) => {
      orderItemsFormArray.push(
        this.fb.group({
          clothingItemId: [item.clothingItemId, Validators.required],
          clothingItemName: [item.clothingItemName, Validators.required],
          price: [item.price, Validators.required],
          quantity: [item.quantity, Validators.required],
        })
      );
    });

    this.updateSubtotal();
  }

  updateOrder(): void {
    if (this.selectedOrder && this.editOrderForm.valid) {
      const updatedOrder: OrderUpdate = this.editOrderForm.value;

      this.ordersService.updateUserOrder(this.selectedOrder.id, updatedOrder).subscribe({
        next: (order) => {
          this.toast.success('Order updated successfully');
          this.loadAllOrders();
          this.selectedOrder = null;
          this.cdr.markForCheck();
        }
      });
    }
  }

  cancelEdit(): void {
    this.selectedOrder = null;
    this.editOrderForm.reset();
  }
}

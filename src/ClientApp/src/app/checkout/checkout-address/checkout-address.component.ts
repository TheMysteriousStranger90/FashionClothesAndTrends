import { Component, ChangeDetectionStrategy, inject, input } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import {ToastService} from '../../core/services/toast.service';
import { UsersService } from '../../users/users.service';

import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { MatButton } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { MatIcon } from '@angular/material/icon';
import { MatStepperNext } from '@angular/material/stepper';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-checkout-address',
    templateUrl: './checkout-address.component.html',
    styleUrls: ['./checkout-address.component.sass'],
    imports: [ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatButton, RouterLink, MatIcon, MatStepperNext]
})
export class CheckoutAddressComponent {
  private usersService = inject(UsersService);
  private toast = inject(ToastService);

  readonly checkoutForm = input.required<FormGroup>();

  protected readonly fields = [
    {name: 'firstName', label: 'First name', autocomplete: 'given-name', wide: false},
    {name: 'lastName', label: 'Last name', autocomplete: 'family-name', wide: false},
    {name: 'addressLine', label: 'Street address', autocomplete: 'street-address', wide: true},
    {name: 'city', label: 'City', autocomplete: 'address-level2', wide: false},
    {name: 'state', label: 'State or region', autocomplete: 'address-level1', wide: false},
    {name: 'postalCode', label: 'Postal code', autocomplete: 'postal-code', wide: false},
    {name: 'country', label: 'Country', autocomplete: 'country-name', wide: false}
  ];

  saveUserAddress(): void {
    const addressForm = this.checkoutForm().get('addressForm');
    if (!addressForm) return;

    this.usersService.updateUserAddress(addressForm.value).subscribe(() => {
      this.toast.success('Address saved');
      // Mark the saved values as the new pristine state so "Save" disables again.
      addressForm.reset(addressForm.value);
    });
  }
}

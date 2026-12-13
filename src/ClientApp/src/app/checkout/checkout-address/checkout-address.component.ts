import { Component, Input , ChangeDetectionStrategy} from '@angular/core';
import { FormGroup } from '@angular/forms';
import {ToastService} from '../../core/services/toast.service';
import { UsersService } from '../../users/users.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  standalone: false,
  selector: 'app-checkout-address',
  templateUrl: './checkout-address.component.html',
  styleUrls: ['./checkout-address.component.sass']
})
export class CheckoutAddressComponent {
  @Input() checkoutForm?: FormGroup;

  constructor(private usersService: UsersService, private toast: ToastService) {}

  saveUserAddress() {
    this.usersService.updateUserAddress(this.checkoutForm?.get('addressForm')?.value).subscribe({
      next: () => {
        this.toast.success('Address saved');
        this.checkoutForm?.get('addressForm')?.reset(this.checkoutForm?.get('addressForm')?.value);
      }
    })
  }
}

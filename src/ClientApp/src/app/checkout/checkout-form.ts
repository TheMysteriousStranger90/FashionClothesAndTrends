import {FormBuilder, FormGroup, Validators} from '@angular/forms';

/** The checkout form shared by the stepper and its steps (address, delivery, payment). */
export function createCheckoutForm(fb: FormBuilder): FormGroup {
  return fb.group({
    addressForm: fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      country: ['', Validators.required],
      city: ['', Validators.required],
      state: ['', Validators.required],
      addressLine: ['', Validators.required],
      postalCode: ['', Validators.required]
    }),
    deliveryForm: fb.group({
      deliveryMethod: ['', Validators.required]
    }),
    paymentForm: fb.group({
      nameOnCard: ['', Validators.required]
    })
  });
}
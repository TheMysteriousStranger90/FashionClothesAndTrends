import { ApiError } from '../../shared/models/problem-details';
import {Component, ChangeDetectionStrategy, inject, signal} from '@angular/core';
import {AccountService} from '../account.service';
import {ActivatedRoute, Router} from '@angular/router';
import { FormControl, FormGroup, Validators, ReactiveFormsModule } from "@angular/forms";
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatFormField, MatLabel, MatError } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';

import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-login',
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.sass'],
    imports: [MatCard, MatCardContent, ReactiveFormsModule, MatFormField, MatLabel, MatInput, MatError, MatButton]
})
export class LoginComponent {

  private readonly accountService = inject(AccountService);
  private readonly router = inject(Router);
  private readonly activatedRoute = inject(ActivatedRoute);

  readonly loginForm = new FormGroup({
    email: new FormControl('', {nonNullable: true, validators: [Validators.required, Validators.email]}),
    password: new FormControl('', {nonNullable: true, validators: [Validators.required]})
  });

  readonly errorMessage = signal('');

  onSubmit(): void {
    this.errorMessage.set('');
    this.accountService.login(this.loginForm.getRawValue()).subscribe({
      next: () => {
        // Back to the page that asked for sign-in, if there was one.
        const returnUrl = this.activatedRoute.snapshot.queryParamMap.get('returnUrl') ?? '/shop';
        void this.router.navigateByUrl(returnUrl);
      },
      error: (err: ApiError) => this.errorMessage.set(err.message)
    });
  }
}

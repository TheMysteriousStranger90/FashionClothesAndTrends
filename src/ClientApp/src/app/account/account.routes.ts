import {Routes} from '@angular/router';

export const ACCOUNT_ROUTES: Routes = [
  {path: 'login', title: 'Sign in', loadComponent: () => import('./login/login.component').then(m => m.LoginComponent)},
  {path: 'register', title: 'Create account', loadComponent: () => import('./register/register.component').then(m => m.RegisterComponent)},
];

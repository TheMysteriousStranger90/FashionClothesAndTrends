import {ApplicationConfig, inject, provideBrowserGlobalErrorListeners, provideEnvironmentInitializer} from '@angular/core';
import {MatIconRegistry} from '@angular/material/icon';
import {provideHttpClient, withInterceptors} from '@angular/common/http';
import {provideNativeDateAdapter} from '@angular/material/core';
import {
  PreloadAllModules,
  TitleStrategy,
  provideRouter,
  withComponentInputBinding,
  withInMemoryScrolling,
  withPreloading
} from '@angular/router';
import {APP_ROUTES} from './app.routes';
import {loadingInterceptor} from './core/interceptors/loading.interceptor';
import {errorInterceptor} from './core/interceptors/error.interceptor';
import {jwtInterceptor} from './core/interceptors/jwt.interceptor';
import {AppTitleStrategy} from './core/services/app-title.strategy';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(
      APP_ROUTES,
      withPreloading(PreloadAllModules),
      // Route params (e.g. ":id") arrive as component inputs.
      withComponentInputBinding(),
      withInMemoryScrolling({scrollPositionRestoration: 'top', anchorScrolling: 'enabled'})
    ),
    {provide: TitleStrategy, useClass: AppTitleStrategy},
    // Datepickers (date of birth, coupon expiry) need a date adapter; the native one is enough here.
    provideNativeDateAdapter(),
    // <mat-icon> renders Material Symbols (loaded in index.html) instead of the legacy Material Icons font.
    provideEnvironmentInitializer(() => inject(MatIconRegistry).setDefaultFontSetClass('material-symbols-outlined')),
    // Order matters: the loader sees every request, errors are mapped before the caller sees them.
    provideHttpClient(withInterceptors([loadingInterceptor, errorInterceptor, jwtInterceptor]))
  ]
};

import {EnvironmentProviders, Provider} from '@angular/core';
import {provideHttpClient} from '@angular/common/http';
import {provideHttpClientTesting} from '@angular/common/http/testing';
import {provideRouter} from '@angular/router';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';
import {provideNativeDateAdapter} from '@angular/material/core';

/**
 * Providers every unit test needs: a fake HTTP backend (no real requests), an empty router
 * and stand-ins for a dialog the component might be opened in.
 */
export const testProviders: (Provider | EnvironmentProviders)[] = [
  provideHttpClient(),
  provideHttpClientTesting(),
  provideRouter([]),
  provideNativeDateAdapter(),
  {provide: MatDialogRef, useValue: {close: () => undefined}},
  {provide: MAT_DIALOG_DATA, useValue: {}}
];

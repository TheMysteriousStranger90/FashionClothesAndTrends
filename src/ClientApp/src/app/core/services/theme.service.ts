import {DOCUMENT, Injectable, computed, effect, inject, signal} from '@angular/core';

export type ColorScheme = 'light' | 'dark';

const STORAGE_KEY = 'color-scheme';

/** Light/dark preference: follows the OS until the user picks one, then remembers the choice. */
@Injectable({providedIn: 'root'})
export class ThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly scheme = signal<ColorScheme>(this.initialScheme());

  readonly colorScheme = this.scheme.asReadonly();
  readonly isDark = computed(() => this.scheme() === 'dark');

  constructor() {
    effect(() => {
      const scheme = this.scheme();
      this.document.documentElement.classList.toggle('theme-dark', scheme === 'dark');
      this.document.querySelector('meta[name="theme-color"]')
        ?.setAttribute('content', scheme === 'dark' ? '#15161a' : '#fbfbfa');
    });
  }

  toggle(): void {
    const next: ColorScheme = this.isDark() ? 'light' : 'dark';
    this.scheme.set(next);
    localStorage.setItem(STORAGE_KEY, next);
  }

  private initialScheme(): ColorScheme {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (stored === 'light' || stored === 'dark') return stored;
    return this.document.defaultView?.matchMedia?.('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }
}

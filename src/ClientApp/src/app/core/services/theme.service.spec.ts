import {TestBed} from '@angular/core/testing';
import {ThemeService} from './theme.service';

describe('ThemeService', () => {
  beforeEach(() => {
    localStorage.clear();
    document.documentElement.classList.remove('theme-dark');
  });

  it('starts from the stored choice', () => {
    localStorage.setItem('color-scheme', 'dark');

    const service = TestBed.inject(ThemeService);
    TestBed.tick();

    expect(service.isDark()).toBe(true);
    expect(document.documentElement.classList.contains('theme-dark')).toBe(true);
  });

  it('toggles the scheme, updates <html> and remembers it', () => {
    localStorage.setItem('color-scheme', 'light');
    const service = TestBed.inject(ThemeService);

    service.toggle();
    TestBed.tick();

    expect(service.colorScheme()).toBe('dark');
    expect(document.documentElement.classList.contains('theme-dark')).toBe(true);
    expect(localStorage.getItem('color-scheme')).toBe('dark');
  });
});
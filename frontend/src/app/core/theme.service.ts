import { Injectable, signal } from '@angular/core';

export type ThemeMode = 'system' | 'light' | 'dark';

const STORAGE_KEY = 'cookbook-theme';
const ORDER: ThemeMode[] = ['system', 'light', 'dark'];

/**
 * Tema chiaro/scuro scelto dall'utente e salvato nel browser.
 * La classe `app-dark` su <html> attiva il tema scuro di PrimeNG (darkModeSelector)
 * e `color-scheme`, da cui dipendono i colori `light-dark()` di styles.css.
 * index.html applica la stessa logica prima dell'avvio di Angular, per evitare lampi.
 */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly media = window.matchMedia('(prefers-color-scheme: dark)');
  readonly mode = signal<ThemeMode>(this.read());

  constructor() {
    this.media.addEventListener('change', () => this.apply());
    this.apply();
  }

  /** Passa al tema successivo: sistema → chiaro → scuro. */
  cycle(): void {
    const next = ORDER[(ORDER.indexOf(this.mode()) + 1) % ORDER.length];
    this.mode.set(next);
    localStorage.setItem(STORAGE_KEY, next);
    this.apply();
  }

  private apply(): void {
    const dark = this.mode() === 'dark' || (this.mode() === 'system' && this.media.matches);
    document.documentElement.classList.toggle('app-dark', dark);
  }

  private read(): ThemeMode {
    const saved = localStorage.getItem(STORAGE_KEY);
    return ORDER.includes(saved as ThemeMode) ? (saved as ThemeMode) : 'system';
  }
}

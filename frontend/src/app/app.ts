import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { ThemeService } from './core/theme.service';

const THEME_LABELS = { system: 'Tema: sistema', light: 'Tema: chiaro', dark: 'Tema: scuro' } as const;
const THEME_ICONS = { system: '◐', light: '☀', dark: '☾' } as const;

@Component({
  imports: [RouterOutlet, RouterLink, ButtonModule],
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  protected readonly theme = inject(ThemeService);
  protected readonly themeLabel = computed(() => THEME_LABELS[this.theme.mode()]);
  protected readonly themeIcon = computed(() => THEME_ICONS[this.theme.mode()]);
}

import { provideHttpClient } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { providePrimeNG } from 'primeng/config';
import { definePreset } from '@primeuix/themes';
import Aura from '@primeuix/themes/aura';

/** Tema "lifestyle": verde salvia come primario e neutri caldi (stone) invece dei grigi freddi. */
const CookbookPreset = definePreset(Aura, {
  semantic: {
    primary: {
      50: '#f2f6f3',
      100: '#dfeae2',
      200: '#c0d5c6',
      300: '#96b9a1',
      400: '#6b9a7a',
      500: '#4b7d5d',
      600: '#3a6449',
      700: '#30503c',
      800: '#284032',
      900: '#21352a',
      950: '#111d16',
    },
    colorScheme: {
      light: {
        surface: {
          0: '#ffffff', 50: '{stone.50}', 100: '{stone.100}', 200: '{stone.200}', 300: '{stone.300}',
          400: '{stone.400}', 500: '{stone.500}', 600: '{stone.600}', 700: '{stone.700}',
          800: '{stone.800}', 900: '{stone.900}', 950: '{stone.950}',
        },
        primary: { color: '{primary.600}', hoverColor: '{primary.700}', activeColor: '{primary.800}' },
      },
      dark: {
        surface: {
          0: '#ffffff', 50: '{stone.50}', 100: '{stone.100}', 200: '{stone.200}', 300: '{stone.300}',
          400: '{stone.400}', 500: '{stone.500}', 600: '{stone.600}', 700: '{stone.700}',
          800: '{stone.800}', 900: '{stone.900}', 950: '{stone.950}',
        },
        primary: { color: '{primary.300}', hoverColor: '{primary.200}', activeColor: '{primary.100}' },
      },
    },
  },
});

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(),
    provideRouter(routes, withComponentInputBinding()),
    providePrimeNG({
      theme: {
        preset: CookbookPreset,
        options: { darkModeSelector: '.app-dark' },
      },
      license:
        'eyJpZCI6ImJjNGQyMTA5LTljNWItNGRhMS1hNmI5LTJhOGEyMmY5MGY5MCIsInByb2R1Y3QiOiJwcmltZXVpIiwidGllciI6ImNvbW11bml0eSIsInR5cGUiOiJkZXYiLCJpYXQiOjE3OTUzNTQxODcsImV4cCI6MTgyNjg5MDE4N30.yGjNv6sEDSNtpIerqHCMRnjf1dXEcl8lV-AXgd_7f2TG1eW_x57tG_M9M2KSO-wxty8mwsnycvnoSFvwFbQQBg',
    }),
  ],
};

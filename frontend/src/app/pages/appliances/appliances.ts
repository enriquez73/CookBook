import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { CookingAppliance } from '../../core/models';
import { RecipeService } from '../../core/recipe.service';

@Component({
  imports: [FormsModule, RouterLink, ButtonModule, InputText],
  selector: 'app-appliances',
  styleUrl: './appliances.css',
  templateUrl: './appliances.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppliancesPage implements OnInit {
  private readonly service = inject(RecipeService);
  protected readonly appliances = signal<CookingAppliance[]>([]);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected name = '';
  protected slug = '';
  protected requiresCookerFunction = false;

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.service.cookingAppliances().subscribe({
      next: (list) => {
        this.appliances.set(list);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Impossibile caricare le attrezzature.');
      },
    });
  }

  protected add(): void {
    this.saving.set(true);
    this.error.set('');
    this.service
      .createCookingAppliance({
        name: this.name,
        slug: this.slug.trim() || null,
        requiresCookerFunction: this.requiresCookerFunction,
      })
      .subscribe({
        next: (created) => {
          this.appliances.update((list) =>
            [...list, created].sort((a, b) => a.name.localeCompare(b.name, 'it')),
          );
          this.name = '';
          this.slug = '';
          this.requiresCookerFunction = false;
          this.saving.set(false);
        },
        error: (e: HttpErrorResponse) => {
          this.saving.set(false);
          this.error.set(this.message(e, 'Creazione non riuscita.'));
        },
      });
  }

  protected remove(appliance: CookingAppliance): void {
    if (!confirm(`Rimuovere l'attrezzatura "${appliance.name}"?`)) return;
    this.error.set('');
    this.service.deleteCookingAppliance(appliance.slug).subscribe({
      next: () => this.appliances.update((list) => list.filter((a) => a.slug !== appliance.slug)),
      error: (e: HttpErrorResponse) => this.error.set(this.message(e, 'Rimozione non riuscita.')),
    });
  }

  /** Estrae il messaggio dal ProblemDetails / ValidationProblem restituito dal backend. */
  private message(e: HttpErrorResponse, fallback: string): string {
    const body = e.error as { detail?: string; errors?: Record<string, string[]> } | null;
    if (body?.errors) return Object.values(body.errors).flat().join(' ');
    return body?.detail ?? fallback;
  }
}

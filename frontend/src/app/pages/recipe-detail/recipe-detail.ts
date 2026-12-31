import { ChangeDetectionStrategy, Component, computed, ElementRef, inject, input, OnInit, signal, viewChild } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Router, RouterLink } from '@angular/router';
import { CookingAppliance, Ingredient, Media, NUTRITION_FIELDS, RecipeDetail, functionLabel } from '../../core/models';
import { RecipeService } from '../../core/recipe.service';
import { Badge } from 'primeng/badge';
import { PanelModule } from 'primeng/panel';
import { ButtonModule } from 'primeng/button';
import { ScrollTopModule } from 'primeng/scrolltop';
import { CookingMode } from './cooking-mode';

@Component({
  imports: [RouterLink, Badge, PanelModule, ButtonModule, ScrollTopModule, CookingMode],
  selector: 'app-recipe-detail',
  styleUrl: './recipe-detail.css',
  templateUrl: './recipe-detail.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RecipeDetailPage implements OnInit {
  readonly id = input.required<string>();
  private readonly service = inject(RecipeService);
  private readonly router = inject(Router);
  private readonly sanitizer = inject(DomSanitizer);
  protected readonly label = functionLabel;
  protected readonly nutritionRows = computed(() => {
    const n = this.recipe()?.nutrition;
    return n ? NUTRITION_FIELDS.filter((f) => n[f.key] !== null && n[f.key] !== undefined).map((f) => ({ ...f, value: n[f.key] as number })) : [];
  });
  protected readonly recipe = signal<RecipeDetail | null>(null);
  protected readonly error = signal('');
  private readonly appliances = signal<CookingAppliance[]>([]);
  protected readonly ingredientGroups = computed(() => {
    const groups: { name: string; items: Ingredient[] }[] = [];
    for (const i of this.recipe()?.ingredients ?? []) {
      const name = i.group ?? '';
      const last = groups.at(-1);
      if (last && last.name === name) last.items.push(i);
      else groups.push({ name, items: [i] });
    }
    return groups;
  });

  /** Modalità cucina aperta; le spunte degli ingredienti restano solo per questa visita della pagina. */
  protected readonly cooking = signal(false);
  protected readonly checkedIngredients = signal<ReadonlySet<number>>(new Set());
  private readonly cookButton = viewChild<ElementRef<HTMLElement>>('cookButton');

  protected closeCooking(): void {
    this.cooking.set(false);
    // Il focus torna al bottone che ha aperto la modalità.
    setTimeout(() => this.cookButton()?.nativeElement.focus());
  }

  ngOnInit(): void {
    this.service.cookingAppliances().subscribe({ next: (a) => this.appliances.set(a) });
    this.service.get(this.id()).subscribe({
      next: (r) => this.recipe.set(r),
      error: () => this.error.set('Ricetta non trovata.'),
    });
  }

  protected photos(): Media[] {
    return this.recipe()?.media.filter((m) => m.kind === 'Photo') ?? [];
  }
  protected videos(): Media[] {
    return this.recipe()?.media.filter((m) => m.kind !== 'Photo') ?? [];
  }

  protected applianceNames(recipe: RecipeDetail): string {
    const names = new Map(this.appliances().map((a) => [a.slug, a.name]));
    return recipe.cookingAppliances.map((slug) => names.get(slug) ?? slug).join(' + ');
  }

  protected embed(url: string): SafeResourceUrl | null {
    const yt = /(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([\w-]{6,})/.exec(url);
    if (yt)
      return this.sanitizer.bypassSecurityTrustResourceUrl(
        `https://www.youtube.com/embed/${yt[1]}`,
      );
    const vimeo = /vimeo\.com\/(\d+)/.exec(url);
    if (vimeo)
      return this.sanitizer.bypassSecurityTrustResourceUrl(
        `https://player.vimeo.com/video/${vimeo[1]}`,
      );
    return null;
  }

  protected remove(): void {
    if (!confirm('Eliminare definitivamente questa ricetta?')) return;
    this.service.delete(this.id()).subscribe({
      next: () => this.router.navigate(['/']),
      error: () => this.error.set('Eliminazione non riuscita.'),
    });
  }
}

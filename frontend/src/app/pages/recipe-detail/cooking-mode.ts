import {
  AfterViewInit, ChangeDetectionStrategy, Component, DestroyRef, ElementRef, computed, inject, input, model, output,
  signal, viewChild,
} from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { Ingredient, RecipeStep } from '../../core/models';

/**
 * Cerca una durata nel testo di un passaggio ("30 minuti", "10–15 minuti", "5 min", "1 ora", "45 secondi")
 * e la restituisce in secondi. Per un intervallo usa il valore più basso.
 */
export function parseDuration(text: string): { seconds: number; label: string } | null {
  const m = /(\d+(?:[.,]\d+)?)(?:\s*(?:[–—-]|a)\s*\d+(?:[.,]\d+)?)?\s*(ore|ora|h|minuti|minuto|min|secondi|secondo|sec)\b/i.exec(text);
  if (!m) return null;
  const value = Number(m[1].replace(',', '.'));
  const unit = m[2].toLowerCase();
  const factor = unit.startsWith('o') || unit === 'h' ? 3600 : unit.startsWith('s') ? 1 : 60;
  const seconds = Math.round(value * factor);
  return seconds > 0 ? { seconds, label: m[0] } : null;
}

export const formatClock = (s: number): string => {
  const h = Math.floor(s / 3600);
  const mm = String(Math.floor((s % 3600) / 60)).padStart(2, '0');
  const ss = String(s % 60).padStart(2, '0');
  return h > 0 ? `${h}:${mm}:${ss}` : `${mm}:${ss}`;
};

interface WakeLockLike {
  release(): Promise<void>;
  addEventListener?(type: 'release', listener: () => void): void;
}

/** Vista a tutto schermo con un passaggio alla volta. Usa un <dialog> modale: focus intrappolato ed Esc nativi. */
@Component({
  selector: 'app-cooking-mode',
  imports: [ButtonModule],
  templateUrl: './cooking-mode.html',
  styleUrl: './cooking-mode.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(document:visibilitychange)': 'onVisibility()' },
})
export class CookingMode implements AfterViewInit {
  readonly title = input.required<string>();
  readonly steps = input.required<RecipeStep[]>();
  readonly ingredients = input.required<Ingredient[]>();
  /** Indici degli ingredienti spuntati: vivono nella pagina, non vengono salvati nell'API. */
  readonly checked = model<ReadonlySet<number>>(new Set());
  readonly closed = output<void>();

  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');
  private readonly nextBtn = viewChild<ElementRef<HTMLElement>>('nextBtn');
  private readonly destroyRef = inject(DestroyRef);

  protected readonly index = signal(0);
  protected readonly showIngredients = signal(false);
  protected readonly step = computed(() => this.steps()[this.index()]);
  protected readonly isLast = computed(() => this.index() >= this.steps().length - 1);
  protected readonly duration = computed(() => (this.step() ? parseDuration(this.step().text) : null));
  protected readonly checkedCount = computed(() => this.checked().size);

  /** Un solo timer alla volta; continua anche cambiando passaggio. */
  protected readonly timer = signal<{ step: number; total: number; remaining: number; done: boolean } | null>(null);
  protected readonly clock = formatClock;
  private interval: ReturnType<typeof setInterval> | null = null;
  private endsAt = 0;
  private wakeLock: WakeLockLike | null = null;
  private requesting = false;
  private destroyed = false;
  private audio: AudioContext | null = null;

  constructor() {
    this.destroyRef.onDestroy(() => {
      this.stopTimer();
      this.releaseWakeLock();
      void this.audio?.close();
    });
  }

  ngAfterViewInit(): void {
    this.dialog().nativeElement.showModal();
    this.nextBtn()?.nativeElement.focus();
    void this.requestWakeLock();
  }

  protected go(delta: number): void {
    const n = this.index() + delta;
    if (n >= 0 && n < this.steps().length) this.index.set(n);
  }

  protected onKey(e: KeyboardEvent): void {
    const t = e.target as HTMLElement;
    if (t.tagName === 'INPUT' && (t as HTMLInputElement).type !== 'checkbox') return;
    if (e.key === 'ArrowRight') { this.go(1); e.preventDefault(); }
    else if (e.key === 'ArrowLeft') { this.go(-1); e.preventDefault(); }
  }

  /** Esc: il <dialog> lancia "cancel"; chiudiamo noi così il componente viene distrutto dalla pagina. */
  protected onCancel(e: Event): void {
    e.preventDefault();
    this.close();
  }

  protected close(): void {
    this.closed.emit();
  }

  protected toggle(i: number): void {
    const next = new Set(this.checked());
    if (next.has(i)) next.delete(i); else next.add(i);
    this.checked.set(next);
  }

  // --- Timer ---

  protected startTimer(seconds: number): void {
    this.stopTimer();
    this.unlockAudio();
    this.endsAt = Date.now() + seconds * 1000;
    this.timer.set({ step: this.index(), total: seconds, remaining: seconds, done: false });
    this.interval = setInterval(() => this.tick(), 250);
  }

  protected cancelTimer(): void {
    this.stopTimer();
    this.timer.set(null);
  }

  private tick(): void {
    const t = this.timer();
    if (!t) return;
    const remaining = Math.max(0, Math.ceil((this.endsAt - Date.now()) / 1000));
    if (remaining !== t.remaining) this.timer.set({ ...t, remaining, done: remaining === 0 });
    if (remaining === 0) {
      this.stopTimer();
      this.alarm();
    }
  }

  private stopTimer(): void {
    if (this.interval) clearInterval(this.interval);
    this.interval = null;
  }

  /** L'AudioContext va creato durante un gesto dell'utente, altrimenti il browser lo blocca. */
  private unlockAudio(): void {
    try {
      this.audio ??= new AudioContext();
      void this.audio.resume();
    } catch {
      this.audio = null;
    }
  }

  private alarm(): void {
    navigator.vibrate?.([400, 200, 400, 200, 400]);
    const ctx = this.audio;
    if (!ctx) return;
    for (let k = 0; k < 3; k++) {
      const start = ctx.currentTime + k * 0.6;
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.frequency.value = 880;
      gain.gain.setValueAtTime(0.0001, start);
      gain.gain.exponentialRampToValueAtTime(0.4, start + 0.02);
      gain.gain.exponentialRampToValueAtTime(0.0001, start + 0.4);
      osc.connect(gain).connect(ctx.destination);
      osc.start(start);
      osc.stop(start + 0.45);
    }
  }

  // --- Wake lock: opzionale, se l'API non c'è non succede nulla. ---

  private async requestWakeLock(): Promise<void> {
    const wl = (navigator as Navigator & { wakeLock?: { request(type: 'screen'): Promise<WakeLockLike> } }).wakeLock;
    if (!wl || this.wakeLock || this.requesting || this.destroyed) return;
    this.requesting = true;
    try {
      const sentinel = await wl.request('screen');
      // Chiuso mentre la richiesta era in corso: rilascia subito.
      if (this.destroyed) { void sentinel.release().catch(() => undefined); return; }
      this.wakeLock = sentinel;
      // Il browser lo rilascia da solo quando la scheda va in background.
      sentinel.addEventListener?.('release', () => { if (this.wakeLock === sentinel) this.wakeLock = null; });
    } catch {
      // Permesso negato o API non utilizzabile: la modalità funziona lo stesso.
    } finally {
      this.requesting = false;
    }
  }

  private releaseWakeLock(): void {
    this.destroyed = true;
    void this.wakeLock?.release().catch(() => undefined);
    this.wakeLock = null;
  }

  /** Al ritorno sulla scheda richiede di nuovo il lock, se il browser l'aveva rilasciato. */
  protected onVisibility(): void {
    if (document.visibilityState === 'visible') void this.requestWakeLock();
  }
}

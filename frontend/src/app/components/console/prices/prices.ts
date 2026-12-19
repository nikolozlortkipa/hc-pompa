import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { PumpTypePrice, PumpTypeRates } from '../../../models/pump-type-price';
import { PumpTypePriceService } from '../../../services/pump-type-price-service';
import { UiService } from '../../../services/ui.service';
import { Icon } from '../../icon/icon';

type RateKey = keyof PumpTypeRates;

/** Input text per rate; '' means the rate is not set. */
type RateDraft = Record<RateKey, string>;

/** Keyed by isStationary. */
type ByKind<T> = Record<'true' | 'false', T>;

const RATE_KEYS: RateKey[] = ['dismantleAssemblePrice', 'additionalStandingPrice', 'idlePrice'];
const MAX_PRICE = 1_000_000;

@Component({
  selector: 'app-prices',
  standalone: true,
  imports: [CommonModule, FormsModule, Icon],
  templateUrl: './prices.html',
  styleUrls: ['./prices.scss'],
})
export class Prices implements OnInit {
  /** Stationary first, then non-stationary. */
  kinds = signal<PumpTypePrice[]>([]);
  drafts: ByKind<RateDraft> = { true: this.emptyDraft(), false: this.emptyDraft() };
  errors = signal<Partial<ByKind<string>>>({});
  saving = signal<boolean | null>(null);
  isLoading = signal(false);
  hasLoaded = signal(false);

  constructor(private priceService: PumpTypePriceService, private ui: UiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.isLoading.set(true);
    this.priceService.getAll()
      .pipe(finalize(() => { this.isLoading.set(false); this.hasLoaded.set(true); }))
      .subscribe({
        next: rows => {
          // Always exactly two rows; anything else the server sends is ignored.
          const kinds = [true, false].map(isStationary =>
            rows.find(row => row.isStationary === isStationary) ?? this.emptyKind(isStationary));
          for (const kind of kinds) this.drafts[this.key(kind)] = this.toDraft(kind);
          this.kinds.set(kinds);
        },
        error: () => this.ui.toast('ფასების ჩატვირთვა ვერ მოხერხდა', 'error'),
      });
  }

  key(kind: PumpTypePrice): 'true' | 'false' {
    return kind.isStationary ? 'true' : 'false';
  }

  title(kind: PumpTypePrice): string {
    return kind.isStationary ? 'სტაციონარი' : 'არასტაციონარი';
  }

  hasAnyPrice(rates: PumpTypeRates): boolean {
    return RATE_KEYS.some(key => rates[key] != null);
  }

  isDirty(kind: PumpTypePrice): boolean {
    const draft = this.drafts[this.key(kind)];
    const saved = this.toDraft(kind);
    return RATE_KEYS.some(key => this.normalize(draft[key]) !== saved[key]);
  }

  onInput(kind: PumpTypePrice): void {
    if (!this.errors()[this.key(kind)]) return;
    this.errors.update(errors => ({ ...errors, [this.key(kind)]: undefined }));
  }

  reset(kind: PumpTypePrice): void {
    this.drafts[this.key(kind)] = this.toDraft(kind);
    this.onInput(kind);
  }

  save(kind: PumpTypePrice): void {
    if (this.saving() != null || !this.isDirty(kind)) return;

    const rates = this.parse(kind);
    if (!rates) return;

    this.saving.set(kind.isStationary);
    this.priceService.update(kind.isStationary, rates)
      .pipe(finalize(() => this.saving.set(null)))
      .subscribe({
        next: result => {
          this.kinds.update(list => list.map(k => k.isStationary === kind.isStationary ? result.price : k));
          this.drafts[this.key(kind)] = this.toDraft(result.price);
          const repriced = result.repricedReports
            ? ` · ფასი განახლდა ${result.repricedReports} რეპორტში`
            : '';
          this.ui.toast(`${this.title(kind)} — ფასები შენახულია${repriced}`, 'success', 4000);
        },
        error: () => this.ui.toast('შენახვა ვერ მოხერხდა', 'error'),
      });
  }

  /** Accepts "81,68" as well as "81.68". Returns null and sets an error when a value is invalid. */
  private parse(kind: PumpTypePrice): PumpTypeRates | null {
    const draft = this.drafts[this.key(kind)];
    const result: PumpTypeRates = { dismantleAssemblePrice: null, additionalStandingPrice: null, idlePrice: null };

    for (const key of RATE_KEYS) {
      // Only stationary pumps have dismantle/assembly; the field is hidden for the others.
      if (key === 'dismantleAssemblePrice' && !kind.isStationary) continue;

      const text = this.normalize(draft[key]);
      if (text === '') continue;

      const value = Number(text);
      if (!Number.isFinite(value) || value < 0 || value > MAX_PRICE) {
        this.errors.update(errors => ({ ...errors, [this.key(kind)]: 'ფასი უნდა იყოს 0-დან 1 000 000-მდე' }));
        return null;
      }
      result[key] = Math.round(value * 100) / 100;
    }

    return result;
  }

  private normalize(text: string | null | undefined): string {
    return (text ?? '').trim().replace(',', '.');
  }

  private emptyKind(isStationary: boolean): PumpTypePrice {
    return { isStationary, plates: [], dismantleAssemblePrice: null, additionalStandingPrice: null, idlePrice: null };
  }

  private emptyDraft(): RateDraft {
    return { dismantleAssemblePrice: '', additionalStandingPrice: '', idlePrice: '' };
  }

  private toDraft(rates: PumpTypeRates): RateDraft {
    const format = (value: number | null | undefined) => value == null ? '' : String(value);
    return {
      dismantleAssemblePrice: format(rates.dismantleAssemblePrice),
      additionalStandingPrice: format(rates.additionalStandingPrice),
      idlePrice: format(rates.idlePrice),
    };
  }
}

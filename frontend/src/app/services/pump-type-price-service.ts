import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PumpTypePrice, PumpTypePriceUpdateResult, PumpTypeRates } from '../models/pump-type-price';
import { ConfigService } from './config.service';

@Injectable({
  providedIn: 'root'
})
export class PumpTypePriceService {
  private configService = inject(ConfigService);
  private http = inject(HttpClient);

  /** Always two entries: stationary, then non-stationary. */
  getAll(): Observable<PumpTypePrice[]> {
    return this.http.get<PumpTypePrice[]>(`${this.configService.backendUrl}/api/PumpTypePrices`);
  }

  /** Sets the rates; matching pending and not-yet-priced reports are repriced. */
  update(isStationary: boolean, rates: PumpTypeRates): Observable<PumpTypePriceUpdateResult> {
    return this.http.put<PumpTypePriceUpdateResult>(`${this.configService.backendUrl}/api/PumpTypePrices`, { isStationary, ...rates });
  }
}

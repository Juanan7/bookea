import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ReadingStats, YearStat, GenreStat, MonthStat } from '../../../core/models/stats.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class StatsApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/reading-stats`;

  getMine(): Observable<ReadingStats> {
    return this.http.get<ReadingStats>(`${this.base}/me`);
  }

  getByYear(): Observable<YearStat[]> {
    return this.http.get<YearStat[]>(`${this.base}/me/by-year`);
  }

  getByGenre(): Observable<GenreStat[]> {
    return this.http.get<GenreStat[]>(`${this.base}/me/by-genre`);
  }

  getByMonth(year: number): Observable<MonthStat[]> {
    return this.http.get<MonthStat[]>(`${this.base}/me/by-month/${year}`);
  }
}

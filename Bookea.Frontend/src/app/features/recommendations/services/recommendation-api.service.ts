import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Recommendation } from '../../../core/models/recommendation.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RecommendationApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/recommendations`;

  getMine(): Observable<Recommendation[]> {
    return this.http.get<Recommendation[]>(this.base);
  }

  refresh(): Observable<Recommendation[]> {
    return this.http.post<Recommendation[]>(`${this.base}/refresh`, {});
  }
}

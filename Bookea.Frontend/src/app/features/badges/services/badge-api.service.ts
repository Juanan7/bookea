import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Badge } from '../../../core/models/badge.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BadgeApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/badges`;

  getAll(): Observable<Badge[]> {
    return this.http.get<Badge[]>(this.base);
  }

  getMine(): Observable<Badge[]> {
    return this.http.get<Badge[]>(`${this.base}/mine`);
  }

  getUserBadges(userId: string): Observable<Badge[]> {
    return this.http.get<Badge[]>(`${this.base}/user/${userId}`);
  }
}

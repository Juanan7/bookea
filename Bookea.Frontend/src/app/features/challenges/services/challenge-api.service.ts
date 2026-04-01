import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ReadingChallenge, UpsertChallengeRequest } from '../../../core/models/challenge.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ChallengeApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/reading-challenges`;

  getAll(): Observable<ReadingChallenge[]> {
    return this.http.get<ReadingChallenge[]>(this.base);
  }

  getById(id: number): Observable<ReadingChallenge> {
    return this.http.get<ReadingChallenge>(`${this.base}/${id}`);
  }

  create(request: UpsertChallengeRequest): Observable<ReadingChallenge> {
    return this.http.post<ReadingChallenge>(this.base, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}

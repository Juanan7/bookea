import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Review, CreateReviewRequest, UpdateReviewRequest } from '../../../core/models/review.models';
import { PagedResult } from '../../../core/models/book.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ReviewApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/reviews`;

  getByBook(bookId: number, page = 1, pageSize = 10): Observable<PagedResult<Review>> {
    const params = new HttpParams().set('bookId', bookId).set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<Review>>(this.base, { params });
  }

  getById(id: number): Observable<Review> {
    return this.http.get<Review>(`${this.base}/${id}`);
  }

  create(request: CreateReviewRequest): Observable<Review> {
    return this.http.post<Review>(this.base, request);
  }

  update(id: number, request: UpdateReviewRequest): Observable<Review> {
    return this.http.put<Review>(`${this.base}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  like(id: number): Observable<void> {
    return this.http.post<void>(`${this.base}/${id}/like`, {});
  }

  unlike(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}/like`);
  }
}

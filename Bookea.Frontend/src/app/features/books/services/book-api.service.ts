import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Book, PagedResult } from '../../../core/models/book.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BookApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/books`;

  search(query: string, lang?: string, page = 1, pageSize = 20): Observable<PagedResult<Book>> {
    let params = new HttpParams().set('q', query).set('page', page).set('pageSize', pageSize);
    if (lang) params = params.set('lang', lang);
    return this.http.get<PagedResult<Book>>(`${this.base}/search`, { params });
  }

  getById(id: number): Observable<Book> {
    return this.http.get<Book>(`${this.base}/${id}`);
  }

  getTrending(count = 20): Observable<Book[]> {
    return this.http.get<Book[]>(`${this.base}/trending`, {
      params: new HttpParams().set('count', count)
    });
  }
}

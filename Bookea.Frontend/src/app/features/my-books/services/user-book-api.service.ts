import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserBook, AddUserBookRequest, UpdateUserBookRequest, ReadingStatus } from '../../../core/models/user-book.models';
import { PagedResult } from '../../../core/models/book.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class UserBookApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/user-books`;

  getAll(status?: ReadingStatus, page = 1, pageSize = 50): Observable<PagedResult<UserBook>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (status !== undefined) params = params.set('status', status);
    return this.http.get<PagedResult<UserBook>>(this.base, { params });
  }

  get(bookId: number): Observable<UserBook> {
    return this.http.get<UserBook>(`${this.base}/${bookId}`);
  }

  add(request: AddUserBookRequest): Observable<UserBook> {
    return this.http.post<UserBook>(this.base, request);
  }

  update(bookId: number, request: UpdateUserBookRequest): Observable<UserBook> {
    return this.http.put<UserBook>(`${this.base}/${bookId}`, request);
  }

  remove(bookId: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${bookId}`);
  }
}

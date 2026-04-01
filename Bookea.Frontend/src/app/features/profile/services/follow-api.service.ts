import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserProfile } from '../../../core/models/user.models';
import { PagedResult } from '../../../core/models/book.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class FollowApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/users`;

  follow(userId: string): Observable<void> {
    return this.http.post<void>(`${this.base}/${userId}/follow`, {});
  }

  unfollow(userId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${userId}/follow`);
  }

  getFollowers(userId: string): Observable<PagedResult<UserProfile>> {
    return this.http.get<PagedResult<UserProfile>>(`${this.base}/${userId}/followers`);
  }

  getFollowing(userId: string): Observable<PagedResult<UserProfile>> {
    return this.http.get<PagedResult<UserProfile>>(`${this.base}/${userId}/following`);
  }

  isFollowing(userId: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.base}/${userId}/is-following`);
  }
}

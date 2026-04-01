import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { AuthResponse, CurrentUser, LoginRequest, RegisterRequest } from '../models/auth.models';
import { TokenStorageService } from './token-storage.service';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenStorage = inject(TokenStorageService);
  private readonly baseUrl = `${environment.apiUrl}/auth`;

  private readonly _currentUser$ = new BehaviorSubject<CurrentUser | null>(
    this.tokenStorage.get()
  );

  readonly currentUser$ = this._currentUser$.asObservable();

  get currentUser(): CurrentUser | null {
    return this._currentUser$.value;
  }

  isAuthenticated(): boolean {
    return !!this._currentUser$.value?.token;
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/register`, request).pipe(
      tap(res => this.storeSession(res))
    );
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, request).pipe(
      tap(res => this.storeSession(res))
    );
  }

  refreshToken(): Observable<AuthResponse> {
    const refreshToken = this.tokenStorage.getRefreshToken();
    return this.http.post<AuthResponse>(`${this.baseUrl}/refresh`, JSON.stringify(refreshToken), {
      headers: { 'Content-Type': 'application/json' }
    }).pipe(
      tap(res => this.storeSession(res))
    );
  }

  logout(): void {
    this.http.post(`${this.baseUrl}/logout`, {}).subscribe({ error: () => {} });
    this.tokenStorage.clear();
    this._currentUser$.next(null);
  }

  private storeSession(res: AuthResponse): void {
    const user: CurrentUser = {
      userId: res.userId,
      email: res.email ?? '',
      displayName: res.displayName ?? '',
      token: res.token,
      refreshToken: res.refreshToken
    };
    this.tokenStorage.save(user);
    this._currentUser$.next(user);
  }
}

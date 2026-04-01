import { Injectable } from '@angular/core';
import { CurrentUser } from '../models/auth.models';

const USER_KEY = 'bookea_user';

@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  save(user: CurrentUser): void {
    localStorage.setItem(USER_KEY, JSON.stringify(user));
  }

  get(): CurrentUser | null {
    const raw = localStorage.getItem(USER_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as CurrentUser;
    } catch {
      return null;
    }
  }

  clear(): void {
    localStorage.removeItem(USER_KEY);
  }

  getToken(): string | null {
    return this.get()?.token ?? null;
  }

  getRefreshToken(): string | null {
    return this.get()?.refreshToken ?? null;
  }
}

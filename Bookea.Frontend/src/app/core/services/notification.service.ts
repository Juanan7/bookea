import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export interface Notification {
  id: number;
  message: string;
  type: 'success' | 'error' | 'info' | 'warning';
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private counter = 0;
  private readonly _notifications$ = new BehaviorSubject<Notification[]>([]);
  readonly notifications$ = this._notifications$.asObservable();

  success(message: string): void {
    this.add(message, 'success');
  }

  error(message: string): void {
    this.add(message, 'error');
  }

  info(message: string): void {
    this.add(message, 'info');
  }

  private add(message: string, type: Notification['type']): void {
    const notification: Notification = { id: ++this.counter, message, type };
    const current = this._notifications$.value;
    this._notifications$.next([...current, notification]);
    setTimeout(() => this.remove(notification.id), 4000);
  }

  remove(id: number): void {
    const current = this._notifications$.value.filter(n => n.id !== id);
    this._notifications$.next(current);
  }
}

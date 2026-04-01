import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from '../services/notification.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notifications = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 0) {
        notifications.error($localize`:@@error.network:Network error. Check your connection.`);
      } else if (error.status >= 500) {
        notifications.error($localize`:@@error.server:Server error. Please try again.`);
      }
      return throwError(() => error);
    })
  );
};

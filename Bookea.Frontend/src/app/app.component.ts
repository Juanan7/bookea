import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NavbarComponent } from './shared/components/navbar/navbar.component';
import { FooterComponent } from './shared/components/footer/footer.component';
import { NotificationService } from './core/services/notification.service';
import { AsyncPipe, NgClass } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavbarComponent, FooterComponent, AsyncPipe, NgClass],
  template: `
    <app-navbar />
    <main class="main-content container-fluid px-0">
      <router-outlet />
    </main>
    <app-footer />

    <div class="toast-container position-fixed bottom-0 end-0 p-3" style="z-index:1200">
      @for (n of notifications.notifications$ | async; track n.id) {
        <div class="toast show align-items-center text-white border-0"
             [ngClass]="{
               'bg-success': n.type === 'success',
               'bg-danger':  n.type === 'error',
               'bg-warning': n.type === 'warning',
               'bg-info':    n.type === 'info'
             }">
          <div class="d-flex">
            <div class="toast-body">{{ n.message }}</div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto"
                    (click)="notifications.remove(n.id)"></button>
          </div>
        </div>
      }
    </div>
  `
})
export class AppComponent {
  readonly notifications = inject(NotificationService);
}

import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { LoginRequest } from '../../../core/models/auth.models';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly notifications = inject(NotificationService);

  model: LoginRequest = { email: '', password: '' };
  submitting = false;

  submit(): void {
    this.submitting = true;
    this.auth.login(this.model).subscribe({
      next: () => {
        this.submitting = false;
        this.router.navigate(['/my-books']);
      },
      error: () => {
        this.submitting = false;
        this.notifications.error($localize`:@@auth.loginError:Invalid email or password.`);
      }
    });
  }
}

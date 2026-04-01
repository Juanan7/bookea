import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { RegisterRequest } from '../../../core/models/auth.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly notifications = inject(NotificationService);

  model: RegisterRequest & { confirmPassword: string } = {
    email: '',
    userName: '',
    password: '',
    confirmPassword: '',
    displayName: ''
  };
  submitting = false;

  submit(): void {
    if (this.model.password !== this.model.confirmPassword) {
      this.notifications.error($localize`:@@auth.passwordMismatch:Passwords do not match.`);
      return;
    }
    this.submitting = true;
    const { confirmPassword, ...request } = this.model;
    this.auth.register(request).subscribe({
      next: () => {
        this.submitting = false;
        this.router.navigate(['/my-books']);
      },
      error: () => {
        this.submitting = false;
        this.notifications.error($localize`:@@auth.registerError:Registration failed. Please try again.`);
      }
    });
  }
}

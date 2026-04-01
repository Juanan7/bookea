import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { UserApiService } from '../services/user-api.service';
import { NotificationService } from '../../../core/services/notification.service';
import { UpdateProfileRequest } from '../../../core/models/user.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-profile-edit',
  standalone: true,
  imports: [FormsModule, SpinnerComponent],
  templateUrl: './profile-edit.component.html'
})
export class ProfileEditComponent implements OnInit {
  private readonly userApi = inject(UserApiService);
  private readonly notifications = inject(NotificationService);
  private readonly router = inject(Router);

  model: UpdateProfileRequest = { displayName: '', bio: '', avatarUrl: '', favoriteGenres: '' };
  loading = true;
  submitting = false;

  ngOnInit(): void {
    this.userApi.getMe().subscribe({
      next: profile => {
        this.model = {
          displayName: profile.displayName ?? '',
          bio: profile.bio ?? '',
          avatarUrl: profile.avatarUrl ?? '',
          favoriteGenres: profile.favoriteGenres ?? ''
        };
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  submit(): void {
    this.submitting = true;
    this.userApi.updateProfile(this.model).subscribe({
      next: profile => {
        this.submitting = false;
        this.notifications.success($localize`:@@profile.saved:Profile updated.`);
        this.router.navigate(['/profile', profile.id]);
      },
      error: () => {
        this.submitting = false;
        this.notifications.error($localize`:@@profile.saveError:Could not update profile.`);
      }
    });
  }
}

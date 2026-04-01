import { Component, OnInit, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { UserApiService } from '../services/user-api.service';
import { FollowApiService } from '../services/follow-api.service';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { UserProfile } from '../../../core/models/user.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { UserAvatarComponent } from '../../../shared/components/user-avatar/user-avatar.component';

@Component({
  selector: 'app-profile-view',
  standalone: true,
  imports: [RouterLink, SpinnerComponent, UserAvatarComponent],
  templateUrl: './profile-view.component.html'
})
export class ProfileViewComponent implements OnInit {
  readonly userId = input.required<string>();

  private readonly userApi = inject(UserApiService);
  private readonly followApi = inject(FollowApiService);
  readonly auth = inject(AuthService);
  private readonly notifications = inject(NotificationService);

  profile: UserProfile | null = null;
  isFollowing = false;
  loading = true;

  get isOwnProfile(): boolean {
    return this.auth.currentUser?.userId === this.userId();
  }

  ngOnInit(): void {
    forkJoin({
      profile: this.userApi.getProfile(this.userId()),
      isFollowing: this.followApi.isFollowing(this.userId())
    }).subscribe({
      next: ({ profile, isFollowing }) => {
        this.profile = profile;
        this.isFollowing = isFollowing;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  toggleFollow(): void {
    if (!this.profile) return;
    const action$ = this.isFollowing
      ? this.followApi.unfollow(this.userId())
      : this.followApi.follow(this.userId());

    action$.subscribe({
      next: () => {
        this.isFollowing = !this.isFollowing;
        if (this.profile) {
          this.profile.followersCount = (this.profile.followersCount ?? 0) + (this.isFollowing ? 1 : -1);
        }
      },
      error: () => this.notifications.error($localize`:@@profile.followError:Could not update follow status.`)
    });
  }
}

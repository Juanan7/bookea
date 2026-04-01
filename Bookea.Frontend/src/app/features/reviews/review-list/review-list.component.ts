import { Component, Input, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Review } from '../../../core/models/review.models';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { ReviewApiService } from '../services/review-api.service';
import { RatingStarsComponent } from '../../../shared/components/rating-stars/rating-stars.component';
import { UserAvatarComponent } from '../../../shared/components/user-avatar/user-avatar.component';

@Component({
  selector: 'app-review-list',
  standalone: true,
  imports: [RatingStarsComponent, UserAvatarComponent, DatePipe],
  templateUrl: './review-list.component.html'
})
export class ReviewListComponent {
  @Input() reviews: Review[] = [];
  @Input() bookId?: number;

  readonly auth = inject(AuthService);
  private readonly reviewApi = inject(ReviewApiService);
  private readonly notifications = inject(NotificationService);

  get currentUserId(): string | null {
    return this.auth.currentUser?.userId ?? null;
  }

  toggleLike(review: Review): void {
    if (!this.currentUserId) return;
    const action$ = review.hasLiked ? this.reviewApi.unlike(review.id) : this.reviewApi.like(review.id);
    action$.subscribe({
      next: () => {
        review.hasLiked = !review.hasLiked;
        review.likesCount += review.hasLiked ? 1 : -1;
      },
      error: () => this.notifications.error($localize`:@@reviews.likeError:Could not update like.`)
    });
  }
}

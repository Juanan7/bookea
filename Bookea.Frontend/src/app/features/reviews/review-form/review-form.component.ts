import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ReviewApiService } from '../services/review-api.service';
import { NotificationService } from '../../../core/services/notification.service';
import { Review, CreateReviewRequest, UpdateReviewRequest } from '../../../core/models/review.models';
import { RatingStarsComponent } from '../../../shared/components/rating-stars/rating-stars.component';

@Component({
  selector: 'app-review-form',
  standalone: true,
  imports: [FormsModule, RatingStarsComponent],
  templateUrl: './review-form.component.html'
})
export class ReviewFormComponent {
  @Input() bookId!: number;
  @Input() existing: Review | null = null;
  @Output() saved = new EventEmitter<Review>();
  @Output() cancelled = new EventEmitter<void>();

  private readonly reviewApi = inject(ReviewApiService);
  private readonly notifications = inject(NotificationService);

  rating = this.existing?.rating ?? 0;
  body = this.existing?.body ?? '';
  spoiler = this.existing?.spoiler ?? false;
  submitting = false;

  setRating(value: number): void {
    this.rating = value;
  }

  submit(): void {
    if (this.rating === 0) {
      this.notifications.error($localize`:@@reviews.ratingRequired:Please select a rating.`);
      return;
    }
    this.submitting = true;
    const obs$ = this.existing
      ? this.reviewApi.update(this.existing.id, { rating: this.rating, body: this.body, spoiler: this.spoiler } as UpdateReviewRequest)
      : this.reviewApi.create({ bookId: this.bookId, rating: this.rating, body: this.body, spoiler: this.spoiler } as CreateReviewRequest);

    obs$.subscribe({
      next: review => {
        this.submitting = false;
        this.notifications.success($localize`:@@reviews.saved:Review saved.`);
        this.saved.emit(review);
      },
      error: () => {
        this.submitting = false;
        this.notifications.error($localize`:@@reviews.saveError:Could not save review.`);
      }
    });
  }
}

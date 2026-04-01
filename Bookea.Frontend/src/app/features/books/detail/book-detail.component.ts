import { Component, OnInit, inject, input } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { catchError, EMPTY, forkJoin } from 'rxjs';
import { BookApiService } from '../services/book-api.service';
import { ReviewApiService } from '../../reviews/services/review-api.service';
import { UserBookApiService } from '../../my-books/services/user-book-api.service';
import { Book, PagedResult } from '../../../core/models/book.models';
import { Review } from '../../../core/models/review.models';
import { ReadingStatus } from '../../../core/models/user-book.models';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { RatingStarsComponent } from '../../../shared/components/rating-stars/rating-stars.component';
import { ReviewListComponent } from '../../reviews/review-list/review-list.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { TruncatePipe } from '../../../shared/pipes/truncate.pipe';

@Component({
  selector: 'app-book-detail',
  standalone: true,
  imports: [DecimalPipe, RatingStarsComponent, ReviewListComponent, SpinnerComponent, TruncatePipe],
  templateUrl: './book-detail.component.html'
})
export class BookDetailComponent implements OnInit {
  readonly id = input.required<number>();

  private readonly bookApi = inject(BookApiService);
  private readonly reviewApi = inject(ReviewApiService);
  private readonly userBookApi = inject(UserBookApiService);
  readonly auth = inject(AuthService);
  private readonly notifications = inject(NotificationService);

  book: Book | null = null;
  reviews: PagedResult<Review> | null = null;
  loading = true;
  descriptionExpanded = false;
  readonly ReadingStatus = ReadingStatus;

  ngOnInit(): void {
    forkJoin({
      book: this.bookApi.getById(this.id()),
      reviews: this.reviewApi.getByBook(this.id())
    }).pipe(
      catchError(() => { this.loading = false; return EMPTY; })
    ).subscribe(({ book, reviews }) => {
      this.book = book;
      this.reviews = reviews;
      this.loading = false;
    });
  }

  addToList(status: ReadingStatus): void {
    if (!this.book) return;
    this.userBookApi.add({ bookId: this.book.id, status }).subscribe({
      next: () => this.notifications.success($localize`:@@myBooks.added:Book added to your list.`),
      error: () => this.notifications.error($localize`:@@myBooks.addError:Could not add book.`)
    });
  }

  getAuthors(): string {
    if (!this.book) return '';
    try {
      const arr = JSON.parse(this.book.authors);
      return Array.isArray(arr) ? arr.join(', ') : this.book.authors;
    } catch { return this.book.authors; }
  }
}

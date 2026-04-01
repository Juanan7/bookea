import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Book } from '../../../core/models/book.models';
import { ReadingStatus } from '../../../core/models/user-book.models';
import { RatingStarsComponent } from '../rating-stars/rating-stars.component';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-book-card',
  standalone: true,
  imports: [RouterLink, RatingStarsComponent],
  templateUrl: './book-card.component.html'
})
export class BookCardComponent {
  @Input({ required: true }) book!: Book;
  @Output() addToList = new EventEmitter<{ book: Book; status: ReadingStatus }>();

  readonly auth = inject(AuthService);
  readonly ReadingStatus = ReadingStatus;

  getAuthors(): string {
    try {
      const arr = JSON.parse(this.book.authors);
      return Array.isArray(arr) ? arr.join(', ') : this.book.authors;
    } catch {
      return this.book.authors;
    }
  }
}

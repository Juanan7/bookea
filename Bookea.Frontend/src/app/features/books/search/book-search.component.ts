import { Component, OnInit, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, switchMap, startWith, catchError } from 'rxjs/operators';
import { EMPTY, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { BookApiService } from '../services/book-api.service';
import { UserBookApiService } from '../../my-books/services/user-book-api.service';
import { Book, PagedResult } from '../../../core/models/book.models';
import { ReadingStatus } from '../../../core/models/user-book.models';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { BookCardComponent } from '../../../shared/components/book-card/book-card.component';
import { PaginationComponent } from '../../../shared/components/pagination/pagination.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-book-search',
  standalone: true,
  imports: [ReactiveFormsModule, BookCardComponent, PaginationComponent, SpinnerComponent],
  templateUrl: './book-search.component.html'
})
export class BookSearchComponent {
  private readonly bookApi = inject(BookApiService);
  private readonly userBookApi = inject(UserBookApiService);
  private readonly auth = inject(AuthService);
  private readonly notifications = inject(NotificationService);

  readonly searchControl = new FormControl('');
  result: PagedResult<Book> | null = null;
  loading = false;
  currentPage = 1;
  currentQuery = '';

  constructor() {
    this.searchControl.valueChanges.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      takeUntilDestroyed()
    ).subscribe(q => {
      this.currentQuery = q ?? '';
      this.currentPage = 1;
      if (this.currentQuery.trim().length >= 2) this.doSearch();
      else this.result = null;
    });
  }

  doSearch(): void {
    if (!this.currentQuery.trim()) return;
    this.loading = true;
    this.bookApi.search(this.currentQuery, undefined, this.currentPage).pipe(
      catchError(() => { this.loading = false; return EMPTY; })
    ).subscribe(r => {
      this.result = r;
      this.loading = false;
    });
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.doSearch();
  }

  onAddToList(event: { book: Book; status: ReadingStatus }): void {
    this.userBookApi.add({ bookId: event.book.id, status: event.status }).subscribe({
      next: () => this.notifications.success($localize`:@@myBooks.added:Book added to your list.`),
      error: () => this.notifications.error($localize`:@@myBooks.addError:Could not add book.`)
    });
  }
}

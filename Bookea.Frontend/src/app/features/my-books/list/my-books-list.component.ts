import { Component, OnInit, inject } from '@angular/core';
import { UserBookApiService } from '../services/user-book-api.service';
import { UserBook, ReadingStatus } from '../../../core/models/user-book.models';
import { ReadingStatusBadgeComponent } from '../../../shared/components/reading-status-badge/reading-status-badge.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-my-books-list',
  standalone: true,
  imports: [ReadingStatusBadgeComponent, SpinnerComponent],
  templateUrl: './my-books-list.component.html'
})
export class MyBooksListComponent implements OnInit {
  private readonly userBookApi = inject(UserBookApiService);

  readonly ReadingStatus = ReadingStatus;
  activeTab = ReadingStatus.CurrentlyReading;
  books: UserBook[] = [];
  loading = false;

  readonly tabs = [
    { status: ReadingStatus.CurrentlyReading, label: $localize`:@@status.currentlyReading:Currently reading` },
    { status: ReadingStatus.WantToRead, label: $localize`:@@status.wantToRead:Want to read` },
    { status: ReadingStatus.Read, label: $localize`:@@status.read:Read` }
  ];

  ngOnInit(): void {
    this.loadTab(this.activeTab);
  }

  loadTab(status: ReadingStatus): void {
    this.activeTab = status;
    this.loading = true;
    this.userBookApi.getAll(status).subscribe(result => {
      this.books = result.items;
      this.loading = false;
    });
  }
}

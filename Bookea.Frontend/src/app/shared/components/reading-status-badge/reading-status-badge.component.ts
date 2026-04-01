import { Component, Input } from '@angular/core';
import { ReadingStatus } from '../../../core/models/user-book.models';

@Component({
  selector: 'app-reading-status-badge',
  standalone: true,
  template: `
    <span class="badge" [class]="badgeClass">{{ label }}</span>
  `
})
export class ReadingStatusBadgeComponent {
  @Input({ required: true }) status!: ReadingStatus;

  get label(): string {
    switch (this.status) {
      case ReadingStatus.WantToRead:      return $localize`:@@status.wantToRead:Want to read`;
      case ReadingStatus.CurrentlyReading: return $localize`:@@status.currentlyReading:Currently reading`;
      case ReadingStatus.Read:             return $localize`:@@status.read:Read`;
      default: return '';
    }
  }

  get badgeClass(): string {
    switch (this.status) {
      case ReadingStatus.WantToRead:       return 'bg-secondary';
      case ReadingStatus.CurrentlyReading: return 'bg-primary';
      case ReadingStatus.Read:             return 'bg-success';
      default: return 'bg-secondary';
    }
  }
}

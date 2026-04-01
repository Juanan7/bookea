import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-rating-stars',
  standalone: true,
  template: `
    <div class="rating-stars d-inline-flex gap-1">
      @for (star of stars; track star) {
        <span class="fs-5"
              [class.text-warning]="star <= value"
              [class.text-muted]="star > value"
              [style.cursor]="readonly ? 'default' : 'pointer'"
              (click)="!readonly && select(star)"
              (mouseenter)="!readonly && (hovered = star)"
              (mouseleave)="!readonly && (hovered = 0)">
          {{ (hovered || value) >= star ? '★' : '☆' }}
        </span>
      }
    </div>
  `
})
export class RatingStarsComponent {
  @Input() value = 0;
  @Input() readonly = false;
  @Output() valueChange = new EventEmitter<number>();

  readonly stars = [1, 2, 3, 4, 5];
  hovered = 0;

  select(star: number): void {
    this.value = star;
    this.valueChange.emit(star);
  }
}

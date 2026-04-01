import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-spinner',
  standalone: true,
  template: `
    @if (visible) {
      <div class="d-flex justify-content-center py-5">
        <div class="spinner-border text-primary" role="status">
          <span class="visually-hidden" i18n="@@spinner.loading">Loading...</span>
        </div>
      </div>
    }
  `
})
export class SpinnerComponent {
  @Input() visible = true;
}

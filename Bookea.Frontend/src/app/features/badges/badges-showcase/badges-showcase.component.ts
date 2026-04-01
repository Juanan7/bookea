import { Component, OnInit, inject } from '@angular/core';
import { BadgeApiService } from '../services/badge-api.service';
import { Badge } from '../../../core/models/badge.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-badges-showcase',
  standalone: true,
  imports: [SpinnerComponent],
  templateUrl: './badges-showcase.component.html'
})
export class BadgesShowcaseComponent implements OnInit {
  private readonly badgeApi = inject(BadgeApiService);

  badges: Badge[] = [];
  loading = true;

  ngOnInit(): void {
    this.badgeApi.getAll().subscribe({
      next: list => { this.badges = list; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  tierLabel(tier: number): string {
    switch (tier) {
      case 1: return 'Bronze';
      case 2: return 'Silver';
      case 3: return 'Gold';
      default: return '';
    }
  }

  tierClass(tier: number): string {
    switch (tier) {
      case 1: return 'text-warning';
      case 2: return 'text-secondary';
      case 3: return 'text-warning fw-bold';
      default: return '';
    }
  }
}

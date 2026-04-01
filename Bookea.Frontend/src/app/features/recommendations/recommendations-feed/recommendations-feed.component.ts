import { Component, OnInit, inject } from '@angular/core';
import { RecommendationApiService } from '../services/recommendation-api.service';
import { NotificationService } from '../../../core/services/notification.service';
import { Recommendation } from '../../../core/models/recommendation.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { BookCardComponent } from '../../../shared/components/book-card/book-card.component';

@Component({
  selector: 'app-recommendations-feed',
  standalone: true,
  imports: [SpinnerComponent, BookCardComponent],
  templateUrl: './recommendations-feed.component.html'
})
export class RecommendationsFeedComponent implements OnInit {
  private readonly recommendationApi = inject(RecommendationApiService);
  private readonly notifications = inject(NotificationService);

  recommendations: Recommendation[] = [];
  loading = true;
  refreshing = false;

  ngOnInit(): void {
    this.recommendationApi.getMine().subscribe({
      next: list => { this.recommendations = list; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  refresh(): void {
    this.refreshing = true;
    this.recommendationApi.refresh().subscribe({
      next: list => {
        this.recommendations = list;
        this.refreshing = false;
        this.notifications.success($localize`:@@recommendations.refreshed:Recommendations updated.`);
      },
      error: () => {
        this.refreshing = false;
        this.notifications.error($localize`:@@recommendations.refreshError:Could not refresh recommendations.`);
      }
    });
  }
}

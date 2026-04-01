import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';

export const RECOMMENDATIONS_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./recommendations-feed/recommendations-feed.component').then(m => m.RecommendationsFeedComponent)
  }
];

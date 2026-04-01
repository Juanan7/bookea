import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';

export const CHALLENGES_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./challenge-dashboard/challenge-dashboard.component').then(m => m.ChallengeDashboardComponent)
  }
];

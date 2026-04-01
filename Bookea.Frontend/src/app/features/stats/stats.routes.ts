import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';

export const STATS_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./stats-dashboard/stats-dashboard.component').then(m => m.StatsDashboardComponent)
  }
];

import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';

export const BADGES_ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./badges-showcase/badges-showcase.component').then(m => m.BadgesShowcaseComponent)
  }
];

import { Routes } from '@angular/router';
import { authGuard } from '../../core/guards/auth.guard';

export const PROFILE_ROUTES: Routes = [
  {
    path: 'edit',
    canActivate: [authGuard],
    loadComponent: () => import('./profile-edit/profile-edit.component').then(m => m.ProfileEditComponent)
  },
  {
    path: ':userId',
    loadComponent: () => import('./profile-view/profile-view.component').then(m => m.ProfileViewComponent)
  }
];

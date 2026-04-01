import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'books', pathMatch: 'full' },
  {
    path: 'auth',
    canActivate: [guestGuard],
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.AUTH_ROUTES)
  },
  {
    path: 'books',
    loadChildren: () => import('./features/books/books.routes').then(m => m.BOOKS_ROUTES)
  },
  {
    path: 'my-books',
    canActivate: [authGuard],
    loadChildren: () => import('./features/my-books/my-books.routes').then(m => m.MY_BOOKS_ROUTES)
  },
  {
    path: 'reviews',
    loadChildren: () => import('./features/reviews/reviews.routes').then(m => m.REVIEWS_ROUTES)
  },
  {
    path: 'profile',
    loadChildren: () => import('./features/profile/profile.routes').then(m => m.PROFILE_ROUTES)
  },
  {
    path: 'challenges',
    canActivate: [authGuard],
    loadChildren: () => import('./features/challenges/challenges.routes').then(m => m.CHALLENGES_ROUTES)
  },
  {
    path: 'badges',
    loadChildren: () => import('./features/badges/badges.routes').then(m => m.BADGES_ROUTES)
  },
  {
    path: 'recommendations',
    canActivate: [authGuard],
    loadChildren: () => import('./features/recommendations/recommendations.routes').then(m => m.RECOMMENDATIONS_ROUTES)
  },
  {
    path: 'stats',
    loadChildren: () => import('./features/stats/stats.routes').then(m => m.STATS_ROUTES)
  },
  { path: '**', redirectTo: 'books' }
];

import { Routes } from '@angular/router';

export const BOOKS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./search/book-search.component').then(m => m.BookSearchComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./detail/book-detail.component').then(m => m.BookDetailComponent)
  }
];

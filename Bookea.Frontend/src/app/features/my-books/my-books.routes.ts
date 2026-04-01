import { Routes } from '@angular/router';

export const MY_BOOKS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./list/my-books-list.component').then(m => m.MyBooksListComponent)
  }
];

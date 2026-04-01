import { Book } from './book.models';

export interface Recommendation {
  id: number;
  userId: string;
  bookId: number;
  score: number;
  reason?: string;
  createdAt: string;
  book?: Book;
}

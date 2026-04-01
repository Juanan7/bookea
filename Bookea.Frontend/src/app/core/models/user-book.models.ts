import { Book } from './book.models';

export enum ReadingStatus {
  WantToRead = 1,
  CurrentlyReading = 2,
  Read = 3
}

export interface UserBook {
  id: number;
  bookId: number;
  status: ReadingStatus;
  statusLabel: string;
  startedAt?: string;
  finishedAt?: string;
  updatedAt: string;
  book?: Book;
}

export interface AddUserBookRequest {
  bookId: number;
  status: ReadingStatus;
}

export interface UpdateUserBookRequest {
  status: ReadingStatus;
  startedAt?: string;
  finishedAt?: string;
}

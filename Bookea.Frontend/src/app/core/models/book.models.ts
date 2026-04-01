export interface Book {
  id: number;
  externalId: string;
  externalSource: string;
  title: string;
  subtitle?: string;
  authors: string;
  publisher?: string;
  publishedDate?: string;
  description?: string;
  pageCount?: number;
  categories?: string;
  language?: string;
  thumbnailUrl?: string;
  isbn13?: string;
  averageRating?: number;
  ratingsCount: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

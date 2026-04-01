export interface ReadingStats {
  userId: string;
  totalBooksRead: number;
  totalPagesRead: number;
  totalReviews: number;
  averageRating?: number;
  currentStreak: number;
  longestStreak: number;
  favoriteGenre?: string;
  booksThisYear: number;
  booksThisMonth: number;
  lastCalculatedAt: string;
}

export interface YearStat {
  year: number;
  count: number;
}

export interface GenreStat {
  genre: string;
  count: number;
}

export interface MonthStat {
  month: number;
  count: number;
}

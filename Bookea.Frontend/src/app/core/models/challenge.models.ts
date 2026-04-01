export interface ReadingChallenge {
  id: number;
  year: number;
  goalBooks: number;
  booksRead: number;
  progressPercentage: number;
}

export interface UpsertChallengeRequest {
  year: number;
  goalBooks: number;
}

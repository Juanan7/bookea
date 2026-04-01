export interface Review {
  id: number;
  userId: string;
  bookId: number;
  rating: number;
  body?: string;
  spoiler: boolean;
  likesCount: number;
  createdAt: string;
  updatedAt: string;
  userName?: string;
  displayName?: string;
  avatarUrl?: string;
  hasLiked?: boolean;
}

export interface CreateReviewRequest {
  bookId: number;
  rating: number;
  body?: string;
  spoiler: boolean;
}

export interface UpdateReviewRequest {
  rating: number;
  body?: string;
  spoiler: boolean;
}

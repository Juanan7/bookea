export interface UserProfile {
  id: string;
  userName?: string;
  displayName?: string;
  bio?: string;
  avatarUrl?: string;
  favoriteGenres?: string;
  email?: string;
  createdAt: string;
  followersCount?: number;
  followingCount?: number;
}

export interface UpdateProfileRequest {
  displayName?: string;
  bio?: string;
  avatarUrl?: string;
  favoriteGenres?: string;
}

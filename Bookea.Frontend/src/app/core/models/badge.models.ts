export interface Badge {
  id: number;
  code: string;
  name: string;
  description: string;
  iconUrl?: string;
  tier: number;
  earnedAt?: string;
  earned?: boolean;
}

export interface UserBadge {
  userId: string;
  badgeId: number;
  earnedAt: string;
}

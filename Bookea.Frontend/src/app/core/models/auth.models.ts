export interface RegisterRequest {
  email: string;
  userName: string;
  password: string;
  displayName?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  userId: string;
  displayName?: string;
  email?: string;
}

export interface CurrentUser {
  userId: string;
  email: string;
  displayName: string;
  token: string;
  refreshToken: string;
}

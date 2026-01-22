// ========== Auth Types ==========

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  role: string;
  expiresAt: string;
}

export interface User {
  username: string;
  role: string;
  token: string;
}

// ========== Short URL Types ==========

export interface ShortUrlResponse {
  id: number;
  originalUrl: string;
  code: string;
  shortUrl: string;
  createdAt: string;
  createdBy: string;
  createdById: number;
}

export interface ShortUrlDetailsResponse {
  id: number;
  originalUrl: string;
  code: string;
  shortUrl: string;
  createdAt: string;
  createdBy: string;
}

export interface CreateShortUrlRequest {
  originalUrl: string;
}

// ========== About Types ==========

export interface AboutInfoResponse {
  id: number;
  title: string;
  content: string;
  lastUpdatedAt: string;
}

export interface UpdateAboutInfoRequest {
  title: string;
  content: string;
}

// ========== API Error ==========

export interface ApiError {
  message: string;
}

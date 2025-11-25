export interface User {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  isArtist: boolean;
  isBidder: boolean;
  galleryName?: string;
  profileImage?: string;
  phoneNumber?: string;
  upiId?: string;
  role?: string;
  createdAt?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginOtpRequest {
  email: string;
  otpCode: string;
}

export interface SendOtpRequest {
  email: string;
  purpose: string;
}

export interface RegisterArtistRequest {
  firstName: string;
  lastName: string;
  galleryName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber: string;
  otpCode: string;
}

export interface RegisterBidderRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber: string;
  otpCode: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  user: User;
}

export interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: string[];
}
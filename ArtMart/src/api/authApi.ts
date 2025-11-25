import api, { createFormData } from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { 
  LoginRequest, 
  LoginOtpRequest, 
  SendOtpRequest, 
  RegisterArtistRequest, 
  RegisterBidderRequest, 
  AuthResponse, 
  ApiResponse, 
  User 
} from '../types/auth';

export const authApi = {
  async login(data: LoginRequest): Promise<AuthResponse> {
    const formData = createFormData(data);
    const response = await api.post<AuthResponse>(API_CONFIG.ENDPOINTS.AUTH.LOGIN, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async loginWithOtp(data: LoginOtpRequest): Promise<AuthResponse> {
    const formData = createFormData(data);
    const response = await api.post<AuthResponse>(API_CONFIG.ENDPOINTS.AUTH.LOGIN_OTP, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async sendOtp(data: SendOtpRequest): Promise<ApiResponse<boolean>> {
    const formData = createFormData(data);
    const response = await api.post<ApiResponse<boolean>>(API_CONFIG.ENDPOINTS.AUTH.SEND_OTP, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async registerArtist(data: RegisterArtistRequest): Promise<ApiResponse<{ user: User }>> {
    const formData = createFormData(data);
    const response = await api.post<ApiResponse<{ user: User }>>(API_CONFIG.ENDPOINTS.AUTH.REGISTER_ARTIST, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async registerBidder(data: RegisterBidderRequest): Promise<ApiResponse<{ user: User }>> {
    const formData = createFormData(data);
    const response = await api.post<ApiResponse<{ user: User }>>(API_CONFIG.ENDPOINTS.AUTH.REGISTER_BIDDER, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async resetPassword(data: { email: string; otpCode: string; newPassword: string }): Promise<ApiResponse<boolean>> {
    const formData = createFormData(data);
    const response = await api.post<ApiResponse<boolean>>(API_CONFIG.ENDPOINTS.AUTH.RESET_PASSWORD, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async refreshToken(refreshToken: string): Promise<AuthResponse> {
    const formData = createFormData({ refreshToken });
    const response = await api.post<AuthResponse>(API_CONFIG.ENDPOINTS.AUTH.REFRESH_TOKEN, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  }
};
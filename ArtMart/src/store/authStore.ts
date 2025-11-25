import { create } from 'zustand';
import { persist, devtools } from 'zustand/middleware';
import { authApi } from '../api/authApi';
import { STORAGE_KEYS } from '../config/constants';
import { showToast } from '../utils/toast';

import type { User, LoginRequest, LoginOtpRequest, SendOtpRequest } from '../types/auth';

interface AuthState {
  user: User | null;
  token: string | null;
  refreshToken: string | null;
  isAuthenticated: boolean;
  loading: boolean;
  error: string | null;
  login: (data: LoginRequest & { rememberMe?: boolean }) => Promise<void>;
  loginWithOtp: (data: LoginOtpRequest) => Promise<void>;
  sendOtp: (data: SendOtpRequest) => Promise<any>;
  refreshAccessToken: () => Promise<void>;
  logout: () => void;
  clearError: () => void;
  setUser: (user: User) => void;
  updateProfile: (data: any) => Promise<void>;
}

export const useAuthStore = create<AuthState>()(
  devtools(
    persist(
      (set) => ({
        user: null,
        token: null,
        refreshToken: null,
        isAuthenticated: false,
        loading: false,
        error: null,

        login: async (data) => {
          const { rememberMe, ...loginData } = data;
          set({ loading: true, error: null });
          
          try {
            const response = await authApi.login(loginData);
            const storage = rememberMe ? localStorage : sessionStorage;
            
            storage.setItem(STORAGE_KEYS.AUTH_TOKEN, response.token);
            storage.setItem(STORAGE_KEYS.REFRESH_TOKEN, response.refreshToken);
            storage.setItem(STORAGE_KEYS.USER, JSON.stringify(response.user));
            
            set({
              loading: false,
              user: response.user,
              token: response.token,
              refreshToken: response.refreshToken,
              isAuthenticated: true
            });
          } catch (error: any) {
            const errorMessage = error.response?.data?.message || error.message || 'Login failed';
            set({
              loading: false,
              error: errorMessage
            });
            throw error;
          }
        },

        loginWithOtp: async (data) => {
          set({ loading: true, error: null });
          
          try {
            const response = await authApi.loginWithOtp(data);
            
            sessionStorage.setItem(STORAGE_KEYS.AUTH_TOKEN, response.token);
            sessionStorage.setItem(STORAGE_KEYS.REFRESH_TOKEN, response.refreshToken);
            sessionStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(response.user));
            
            set({
              loading: false,
              user: response.user,
              token: response.token,
              refreshToken: response.refreshToken,
              isAuthenticated: true
            });
          } catch (error: any) {
            const errorMessage = error.response?.data?.message || error.message || 'OTP login failed';
            set({
              loading: false,
              error: errorMessage
            });
            throw error;
          }
        },

        sendOtp: async (data) => {
          set({ error: null });
          
          try {
            const response = await authApi.sendOtp(data);
            return response;
          } catch (error: any) {
            const errorMessage = error.response?.data?.message || error.message || 'Failed to send OTP';
            set({ error: errorMessage });
            throw error;
          }
        },

        refreshAccessToken: async () => {
          const refreshToken = localStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN) || sessionStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN);
          
          if (!refreshToken) {
            set({ user: null, token: null, refreshToken: null, isAuthenticated: false });
            return;
          }
          
          try {
            const response = await authApi.refreshToken(refreshToken);
            const storage = localStorage.getItem(STORAGE_KEYS.AUTH_TOKEN) ? localStorage : sessionStorage;
            
            storage.setItem(STORAGE_KEYS.AUTH_TOKEN, response.token);
            storage.setItem(STORAGE_KEYS.REFRESH_TOKEN, response.refreshToken);
            
            set({
              token: response.token,
              refreshToken: response.refreshToken
            });
          } catch (error) {
            set({ user: null, token: null, refreshToken: null, isAuthenticated: false });
            localStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
            localStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
            localStorage.removeItem(STORAGE_KEYS.USER);
            sessionStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
            sessionStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
            sessionStorage.removeItem(STORAGE_KEYS.USER);
          }
        },

        logout: () => {
          localStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
          localStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
          localStorage.removeItem(STORAGE_KEYS.USER);
          sessionStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
          sessionStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
          sessionStorage.removeItem(STORAGE_KEYS.USER);
          
          set({
            user: null,
            token: null,
            refreshToken: null,
            isAuthenticated: false
          });
          
          showToast.success('Logged out successfully');
        },

        clearError: () => set({ error: null }),
        
        setUser: (user) => set({ user, isAuthenticated: true }),

        updateProfile: async (data) => {
          set({ loading: true, error: null });
          
          try {
            const { default: api } = await import('../api/axiosConfig');
            const response = await api.put('/users/profile', data);
            
            const updatedUser = response.data;
            const storage = localStorage.getItem(STORAGE_KEYS.AUTH_TOKEN) ? localStorage : sessionStorage;
            storage.setItem(STORAGE_KEYS.USER, JSON.stringify(updatedUser.data));
            
            set({
              loading: false,
              user: updatedUser.data
            });
          } catch (error: any) {
            const errorMessage = error.response?.data?.message || error.message || 'Failed to update profile';
            set({
              loading: false,
              error: errorMessage
            });
            throw error;
          }
        }
      }),
      { 
        name: 'auth-store',
        partialize: (state) => ({ 
          user: state.user, 
          token: state.token,
          refreshToken: state.refreshToken,
          isAuthenticated: state.isAuthenticated 
        }),
        onRehydrateStorage: () => (state) => {
          if (state) {
            const token = localStorage.getItem(STORAGE_KEYS.AUTH_TOKEN) || sessionStorage.getItem(STORAGE_KEYS.AUTH_TOKEN);
            const refreshToken = localStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN) || sessionStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN);
            const user = localStorage.getItem(STORAGE_KEYS.USER) || sessionStorage.getItem(STORAGE_KEYS.USER);
            
            if (token && user) {
              try {
                const parsedUser = JSON.parse(user);
                state.user = parsedUser;
                state.token = token;
                state.refreshToken = refreshToken;
                state.isAuthenticated = true;
              } catch (error) {
                console.error('Failed to parse user data:', error);
                // Clear invalid data
                localStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
                localStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
                localStorage.removeItem(STORAGE_KEYS.USER);
                sessionStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
                sessionStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
                sessionStorage.removeItem(STORAGE_KEYS.USER);
                state.user = null;
                state.token = null;
                state.refreshToken = null;
                state.isAuthenticated = false;
              }
            } else {
              state.user = null;
              state.token = null;
              state.refreshToken = null;
              state.isAuthenticated = false;
            }
          }
        }
      }
    ),
    { name: 'AuthStore' }
  )
);
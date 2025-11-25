import axios from 'axios';
import { API_CONFIG, STORAGE_KEYS } from '../config/constants';
import { showToast } from '../utils/toast';

// Simple cache for API responses
const apiCache = new Map<string, { data: any; timestamp: number }>();
const CACHE_DURATION = 5 * 60 * 1000; // 5 minutes

const api = axios.create({
  baseURL: API_CONFIG.BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Public endpoints that don't require authentication
const PUBLIC_ENDPOINTS = [
  '/artworks/active',
  '/artworks/upcoming',
  '/artworks/completed',
  '/auth/login',
  '/auth/login/otp',
  '/auth/send-otp',
  '/auth/register/artist/otp',
  '/auth/register/bidder/otp',
  '/auth/reset-password'
];

// Request interceptor with caching
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem(STORAGE_KEYS.AUTH_TOKEN) || sessionStorage.getItem(STORAGE_KEYS.AUTH_TOKEN);
    
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    
    // Check cache for GET requests
    if (config.method === 'get') {
      const cacheKey = `${config.method}:${config.url}:${JSON.stringify(config.params || {})}`;
      const cached = apiCache.get(cacheKey);
      const now = Date.now();
      
      // Return cached response if valid
      if (cached && now - cached.timestamp < CACHE_DURATION) {
        return Promise.reject({ __cached: true, data: cached.data });
      }
    }
    
    return config;
  },
  (error) => Promise.reject(error)
);

// Utility function
export const createFormData = (data: Record<string, any>): FormData => {
  const formData = new FormData();
  Object.entries(data).forEach(([key, value]) => {
    if (value !== undefined && value !== null) {
      formData.append(key, value);
    }
  });
  return formData;
};

let isRefreshing = false;
let refreshPromise: Promise<string> | null = null;
let failedQueue: Array<{ resolve: (token: string) => void; reject: (error: any) => void }> = [];

const processQueue = (error: any, token: string | null = null) => {
  failedQueue.forEach(({ resolve, reject }) => {
    error ? reject(error) : resolve(token!);
  });
  failedQueue = [];
};

const refreshToken = async (): Promise<string> => {
  const refreshToken = localStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN) || sessionStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN);
  
  if (!refreshToken) throw new Error('No refresh token');
  
  const formData = createFormData({ refreshToken });
  
  const response = await axios.post(`${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.AUTH.REFRESH_TOKEN}`, formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  });
  
  const { token: newToken, refreshToken: newRefreshToken } = response.data;
  const storage = localStorage.getItem(STORAGE_KEYS.AUTH_TOKEN) ? localStorage : sessionStorage;
  
  storage.setItem(STORAGE_KEYS.AUTH_TOKEN, newToken);
  storage.setItem(STORAGE_KEYS.REFRESH_TOKEN, newRefreshToken);
  
  // Update auth store
  const { useAuthStore } = await import('../store/authStore');
  useAuthStore.setState({ token: newToken, refreshToken: newRefreshToken });
  
  return newToken;
};

const clearAuth = async () => {
  [localStorage, sessionStorage].forEach(storage => {
    [STORAGE_KEYS.AUTH_TOKEN, STORAGE_KEYS.REFRESH_TOKEN, STORAGE_KEYS.USER].forEach(key => storage.removeItem(key));
  });
  
  const { useAuthStore } = await import('../store/authStore');
  useAuthStore.setState({ user: null, token: null, refreshToken: null, isAuthenticated: false });
};

// Response interceptor with caching
api.interceptors.response.use(
  (response) => {
    // Cache GET responses
    if (response.config.method === 'get') {
      const cacheKey = `${response.config.method}:${response.config.url}:${JSON.stringify(response.config.params || {})}`;
      apiCache.set(cacheKey, {
        data: response,
        timestamp: Date.now()
      });
    }
    return response;
  },
  async (error) => {
    // Handle cached responses
    if (error.__cached) {
      return Promise.resolve(error.data);
    }
    
    const originalRequest = error.config;
    
    if (error.response?.status === 401 && !originalRequest._retry && !PUBLIC_ENDPOINTS.some(endpoint => originalRequest.url?.includes(endpoint))) {
      originalRequest._retry = true;
      
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        }).then(token => {
          originalRequest.headers.Authorization = `Bearer ${token}`;
          return api(originalRequest);
        });
      }
      
      isRefreshing = true;
      
      try {
        if (!refreshPromise) {
          refreshPromise = refreshToken();
        }
        
        const newToken = await refreshPromise;
        processQueue(null, newToken);
        originalRequest.headers.Authorization = `Bearer ${newToken}`;
        
        return api(originalRequest);
      } catch (refreshError) {
        processQueue(refreshError, null);
        await clearAuth();
        showToast.warning('Session expired. Please login again.');
        window.location.href = '/login';
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
        refreshPromise = null;
      }
    }
    
    return Promise.reject(error);
  }
);



// Automatic cache cleanup
setInterval(() => {
  const now = Date.now();
  for (const [key, entry] of apiCache.entries()) {
    if (now - entry.timestamp > CACHE_DURATION) {
      apiCache.delete(key);
    }
  }
}, 60000); // Cleanup every minute

// Cache management functions
export const invalidateCache = (pattern: string) => {
  for (const key of apiCache.keys()) {
    if (key.includes(pattern)) {
      apiCache.delete(key);
    }
  }
};

export const clearCache = () => {
  apiCache.clear();
};

export default api;
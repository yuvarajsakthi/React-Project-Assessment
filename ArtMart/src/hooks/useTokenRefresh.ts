import { useEffect, useRef } from 'react';
import { useAuthStore } from '../store/authStore';

const TOKEN_REFRESH_INTERVAL = 10 * 60 * 1000; // 10 minutes
const TOKEN_EXPIRY_BUFFER = 5 * 60; // 5 minutes before expiry

export const useTokenRefresh = () => {
  const { isAuthenticated, refreshAccessToken, token } = useAuthStore();
  const isRefreshingRef = useRef(false);
  const intervalRef = useRef<number | null>(null);

  useEffect(() => {
    if (!isAuthenticated || !token) {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
        intervalRef.current = null;
      }
      return;
    }

    const checkAndRefresh = async () => {
      if (isRefreshingRef.current) return;
      
      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        if (!payload.exp) return;
        
        const currentTime = Date.now() / 1000;
        const timeUntilExpiry = payload.exp - currentTime;
        
        if (timeUntilExpiry < TOKEN_EXPIRY_BUFFER) {
          isRefreshingRef.current = true;
          await refreshAccessToken();
        }
      } catch (error) {
        console.error('Token refresh check failed:', error);
      } finally {
        isRefreshingRef.current = false;
      }
    };

    // Clear existing interval
    if (intervalRef.current) {
      clearInterval(intervalRef.current);
    }

    // Add initial check
    checkAndRefresh();
    
    // Set up new interval
    intervalRef.current = setInterval(checkAndRefresh, TOKEN_REFRESH_INTERVAL);

    return () => {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
        intervalRef.current = null;
      }
      isRefreshingRef.current = false;
    };
  }, [isAuthenticated, token]);
};
import { useAuthStore } from '../store/authStore';

export const useAuth = () => {
  const {
    user,
    isAuthenticated,
    loading,
    error,
    login,
    loginWithOtp,
    sendOtp,
    logout,
    clearError
  } = useAuthStore();

  return {
    user,
    isAuthenticated,
    loading,
    error,
    login,
    loginWithOtp,
    sendOtp,
    logout,
    clearError,
  };
};
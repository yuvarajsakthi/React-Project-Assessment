export const API_CONFIG = {
  BASE_URL: import.meta.env.VITE_API_BASE_URL || 'https://localhost:7228/api',
  ENDPOINTS: {
    // Auth endpoints
    AUTH: {
      LOGIN: '/Auth/login',
      LOGIN_OTP: '/Auth/login/otp',
      SEND_OTP: '/Auth/send-otp',
      REGISTER_ARTIST: '/Auth/register/artist/otp',
      REGISTER_BIDDER: '/Auth/register/bidder/otp',
      RESET_PASSWORD: '/Auth/reset-password'
    },
    // Artwork endpoints
    ARTWORK: {
      ACTIVE: '/artworks/active',
      UPCOMING: '/artworks/upcoming',
      COMPLETED: '/artworks/completed',
      MINE: '/artworks/mine',
      DETAILS: '/artworks',
      UPLOAD: '/artworks/upload',
      UPDATE: '/artworks',
      DELETE: '/artworks',
      END_AUCTION: '/artworks/end'
    },
    // Bid endpoints
    BID: {
      PLACE: '/bids/place',
      MY_BIDS: '/bids/my-bids',
      ARTWORK_BIDS: '/bids/artwork',
      HIGHEST: '/bids/highest'
    },
    // Dashboard endpoints
    DASHBOARD: {
      ARTIST: '/Dashboard/artist',
      BIDDER: '/Dashboard/bidder'
    }
  }
};

export const getAuthToken = (): string | null => {
  return localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
};

export const getAuthHeaders = (): Record<string, string> => {
  const token = getAuthToken();
  return {
    'Content-Type': 'application/json',
    ...(token && { Authorization: `Bearer ${token}` })
  };
};
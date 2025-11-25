export const API_CONFIG = {
  BASE_URL: import.meta.env.VITE_API_BASE_URL || 'https://localhost:7228/api',
  SIGNALR_URL: import.meta.env.VITE_SIGNALR_URL || 'http://localhost:5020/auctionHub',
  TIMEOUT: 10000,
  ENDPOINTS: {
    AUTH: {
      LOGIN: '/auth/login',
      LOGIN_OTP: '/auth/login/otp',
      SEND_OTP: '/auth/send-otp',
      REGISTER_ARTIST: '/auth/register/artist/otp',
      REGISTER_BIDDER: '/auth/register/bidder/otp',
      RESET_PASSWORD: '/auth/reset-password',
      REFRESH_TOKEN: '/auth/refresh-token'
    },
    ARTWORK: {
      ACTIVE: '/artworks/active',
      UPCOMING: '/artworks/upcoming',
      COMPLETED: '/artworks/completed',
      MINE: '/artworks/mine',
      DETAILS: '/artworks',
      UPLOAD: '/artworks/upload',
      UPDATE: '/artworks',
      DELETE: '/artworks',
      END_AUCTION: '/artworks'
    },
    BID: {
      PLACE: '/bids/place',
      MY_BIDS: '/bids/my-bids',
      ARTWORK_BIDS: '/bids/artwork',
      HIGHEST: '/bids/highest'
    },
    DASHBOARD: {
      ARTIST: '/dashboard/artist',
      BIDDER: '/dashboard/bidder'
    },
    NOTIFICATION: {
      GET_ALL: '/notifications',
      MARK_READ: '/notifications/mark-read'
    },
    TRANSACTION: {
      GET_ALL: '/transactions',
      GET_BY_ID: '/transactions/artwork',
      MY_SALES: '/transactions/my-sales',
      MY_PURCHASES: '/transactions/my-purchases',
      INITIATE: '/transactions/initiate',
      CONFIRM: '/transactions/confirm'
    }
  }
};

export const APP_ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  REGISTER: '/register',
  DASHBOARD: '/dashboard',
  AUCTION: '/auction',
  ARTISTS: '/artists',
  BIDS: '/bids',
  TRANSACTIONS: '/transactions',
  NOTIFICATIONS: '/notifications',
  SETTINGS: '/settings',
  // Artist routes
  ARTIST_DASHBOARD: '/artist-dashboard',
  MY_ARTWORKS: '/my-artworks',
  UPLOAD_ARTWORK: '/upload-artwork',
  MY_SALES: '/my-sales',
  HOW_TO_SELL: '/how-to-sell',
  // Bidder routes
  BIDDER_DASHBOARD: '/bidder-dashboard',
  MY_BIDS: '/my-bids',
  ART_CATALOG: '/art-catalog',
  MY_PURCHASES: '/my-purchases',
  MY_WINS: '/my-wins',
  HOW_TO_BID: '/how-to-bid',
  // Common routes
  CONTACT_US: '/contact-us',
  ABOUT_US: '/about-us',
  TERMS_CONDITIONS: '/terms-conditions',
  PRIVACY_POLICY: '/privacy-policy'
};

export const STORAGE_KEYS = {
  AUTH_TOKEN: 'authToken',
  REFRESH_TOKEN: 'refreshToken',
  USER: 'user'
};

export const USER_ROLES = {
  ARTIST: 'Artist',
  BIDDER: 'Bidder'
} as const;
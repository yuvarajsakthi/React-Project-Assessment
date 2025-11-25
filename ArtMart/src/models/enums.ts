export const UserRole = {
  ARTIST: 'Artist',
  BIDDER: 'Bidder'
} as const;

export const AuctionStatus = {
  UPCOMING: 'Upcoming',
  ACTIVE: 'Active',
  COMPLETED: 'Completed'
} as const;

export const TransactionStatus = {
  PENDING: 'Pending',
  COMPLETED: 'Completed',
  FAILED: 'Failed',
  CANCELLED: 'Cancelled'
} as const;

export const NotificationType = {
  BID_PLACED: 'BidPlaced',
  AUCTION_WON: 'AuctionWon',
  AUCTION_ENDED: 'AuctionEnded',
  PAYMENT_RECEIVED: 'PaymentReceived',
  GENERAL: 'General'
} as const;

export const ArtworkCategory = {
  PAINTING: 'Painting',
  SCULPTURE: 'Sculpture',
  PHOTOGRAPHY: 'Photography',
  DIGITAL_ART: 'Digital Art',
  MIXED_MEDIA: 'Mixed Media',
  DRAWING: 'Drawing'
} as const;

export const PaymentStatus = {
  PENDING: 'Pending',
  PROCESSING: 'Processing',
  COMPLETED: 'Completed',
  FAILED: 'Failed',
  REFUNDED: 'Refunded'
} as const;
export type ArtworkCategory = 'Painting' | 'Sculpture' | 'Photography' | 'DigitalArt' | 'Drawing' | 'PrintMaking' | 'MixedMedia' | 'Ceramics' | 'Textile' | 'Abstract';
export type AuctionStatus = 'Upcoming' | 'Live' | 'Active' | 'Ended' | 'Completed';

export interface ArtworkDto {
  artworkId: string;
  title: string;
  description?: string;
  category: ArtworkCategory;
  startingPrice: number;
  startingBid: number;
  currentBid?: number;
  bidCount: number;
  auctionStartTime: string;
  auctionEndTime: string;
  auctionStartTimeFormatted?: string;
  auctionEndTimeFormatted?: string;
  endTime: string;
  createdAt: string;
  artistId: string;
  artistName: string;
  galleryName?: string;
  winnerId?: string;
  winnerName?: string;
  timeRemaining: string;
  isActive: boolean;
  status: AuctionStatus;
  artworkImage: string;
  imageMetadata?: string;
  additionalImages?: string;
  medium?: string;
  dimensions?: string;
  yearCreated?: number;
}

export interface ArtworkDetailsDto extends ArtworkDto {
  bids: BidDto[];
  highestBid?: BidDto;
  medium?: string;
  dimensions?: string;
  yearCreated?: number;
}

export interface BidDto {
  bidId: string;
  bidAmount: number;
  bidTime: string;
  artworkId: string;
  artworkTitle: string;
  bidderName: string;
  isWinningBid: boolean;
  auctionEndTime?: string;
  isPaymentCompleted: boolean;
}

export interface CreateArtworkRequest {
  title: string;
  description?: string;
  category: ArtworkCategory;
  startingPrice: number;
  auctionStartTime: string;
  auctionEndTime: string;
}

export interface PlaceBidRequest {
  artworkId: string;
  bidAmount: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
}
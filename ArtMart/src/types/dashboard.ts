export interface ArtistDashboard {
  totalArtworks: number;
  activeAuctions: number;
  soldArtworks: number;
  totalEarnings: number;
  totalBidsReceived: number;
  averageSellingPrice: number;
  recentArtworks: RecentArtwork[];
  recentSales: RecentSale[];
  monthlyEarnings: MonthlyEarning[];
}

export interface BidderDashboard {
  totalBids: number;
  wonAuctions: number;
  activeBids: number;
  auctionsJoined: number;
  totalSpent: number;
  averageWinningBid: number;
  winRate: number;
  recentBids: RecentBid[];
  recentPurchases: RecentPurchase[];
}

export interface RecentArtwork {
  artworkId: string;
  title: string;
  currentBid: number;
  status: string;
}

export interface RecentSale {
  transactionId: string;
  artworkTitle: string;
  amount: number;
  transactionDate: string;
}

export interface RecentBid {
  bidId: string;
  bidAmount: number;
  artworkTitle: string;
  isWinningBid: boolean;
}

export interface RecentPurchase {
  transactionId: string;
  artworkTitle: string;
  amount: number;
  transactionDate: string;
}

export interface MonthlyEarning {
  month: number;
  year: number;
  earnings: number;
  salesCount: number;
  monthName: string;
}
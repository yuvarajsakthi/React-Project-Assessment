import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { bidApi } from '../api/bidApi';
import type { BidDto, PlaceBidRequest } from '../types/artwork';

interface BidState {
  myBids: BidDto[];
  artworkBids: Record<string, BidDto[]>;
  highestBids: Record<string, BidDto>;
  loading: boolean;
  error: string | null;
  placeBid: (data: PlaceBidRequest) => Promise<void>;
  fetchMyBids: () => Promise<void>;
  fetchBidsForArtwork: (artworkId: string) => Promise<void>;
  fetchHighestBid: (artworkId: string) => Promise<void>;
  withdrawBid: (bidId: string) => Promise<void>;
  clearError: () => void;
}

export const useBidStore = create<BidState>()(devtools((set, get) => ({
  myBids: [],
  artworkBids: {},
  highestBids: {},
  loading: false,
  error: null,

  placeBid: async (data) => {
    set({ loading: true, error: null });
    try {
      const response = await bidApi.placeBid(data);
      const { myBids, highestBids } = get();
      
      if (response.data) {
        set({
          loading: false,
          myBids: [response.data, ...myBids],
          highestBids: { ...highestBids, [response.data.artworkId]: response.data }
        });
        const { invalidateCache } = await import('../api/axiosConfig');
        invalidateCache('bids');
        invalidateCache('artworks');
      } else {
        set({ loading: false });
      }
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to place bid' });
    }
  },

  fetchMyBids: async () => {
    set({ loading: true, error: null });
    try {
      const response = await bidApi.getMyBids();
      set({ myBids: response.data || [], loading: false });
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch my bids', loading: false });
    }
  },

  fetchBidsForArtwork: async (artworkId) => {
    try {
      const response = await bidApi.getBidsForArtwork(artworkId);
      const { artworkBids } = get();
      set({ 
        artworkBids: { ...artworkBids, [artworkId]: response.data || [] }
      });
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch artwork bids' });
    }
  },

  fetchHighestBid: async (artworkId) => {
    try {
      const response = await bidApi.getHighestBid(artworkId);
      if (response.data) {
        const { highestBids } = get();
        set({ 
          highestBids: { ...highestBids, [artworkId]: response.data }
        });
      }
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch highest bid' });
    }
  },

  withdrawBid: async (bidId) => {
    try {
      await bidApi.withdrawBid(bidId);
      const { myBids } = get();
      set({ myBids: myBids.filter(bid => bid.bidId !== bidId) });
    } catch (error: any) {
      set({ error: error.message || 'Failed to withdraw bid' });
    }
  },

  clearError: () => set({ error: null })
}), { name: 'BidStore' }));
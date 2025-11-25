import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { dashboardApi } from '../api/dashboardApi';
import type { ArtistDashboard, BidderDashboard } from '../types/dashboard';

interface DashboardState {
  artistDashboard: ArtistDashboard | null;
  bidderDashboard: BidderDashboard | null;
  loading: boolean;
  error: string | null;
  fetchArtistDashboard: () => Promise<void>;
  fetchBidderDashboard: () => Promise<void>;
  clearError: () => void;
}

export const useDashboardStore = create<DashboardState>()(devtools((set) => ({
  artistDashboard: null,
  bidderDashboard: null,
  loading: false,
  error: null,

  fetchArtistDashboard: async () => {
    set({ loading: true, error: null });
    try {
      const response = await dashboardApi.getArtistDashboard();
      set({ loading: false, artistDashboard: response.data || null });
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to fetch artist dashboard' });
    }
  },

  fetchBidderDashboard: async () => {
    set({ loading: true, error: null });
    try {
      const response = await dashboardApi.getBidderDashboard();
      set({ loading: false, bidderDashboard: response.data || null });
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to fetch bidder dashboard' });
    }
  },

  clearError: () => set({ error: null })
}), { name: 'DashboardStore' }));
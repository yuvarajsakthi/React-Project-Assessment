import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { artworkApi } from '../api/artworkApi';
import toast from 'react-hot-toast';
import type { ArtworkDto, ArtworkDetailsDto, CreateArtworkRequest } from '../types/artwork';

interface ArtworkState {
  artworks: ArtworkDto[];
  activeArtworks: ArtworkDto[];
  upcomingArtworks: ArtworkDto[];
  completedArtworks: ArtworkDto[];
  myArtworks: ArtworkDto[];
  currentArtwork: ArtworkDetailsDto | null;
  loading: boolean;
  error: string | null;
  fetchActiveArtworks: () => Promise<void>;
  fetchUpcomingArtworks: () => Promise<void>;
  fetchCompletedArtworks: () => Promise<void>;
  fetchMyArtworks: () => Promise<void>;
  fetchArtworkById: (id: string) => Promise<void>;
  uploadArtwork: (data: CreateArtworkRequest, images: File[]) => Promise<void>;
  updateArtwork: (id: string, data: CreateArtworkRequest, images?: File[]) => Promise<void>;
  deleteArtwork: (id: string) => Promise<void>;
  endAuction: (id: string) => Promise<void>;
  initiateTransaction: (artworkId: string, upiId: string) => Promise<void>;
  clearError: () => void;
  clearCurrentArtwork: () => void;
}

export const useArtworkStore = create<ArtworkState>()(devtools((set, get) => ({
  artworks: [],
  activeArtworks: [],
  upcomingArtworks: [],
  completedArtworks: [],
  myArtworks: [],
  currentArtwork: null,
  loading: false,
  error: null,

  fetchActiveArtworks: async () => {
    set({ loading: true, error: null });
    try {
      const response = await artworkApi.getActiveArtworks();
      set({ loading: false, activeArtworks: response.data || [] });
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to fetch active artworks';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
    }
  },

  fetchUpcomingArtworks: async () => {
    try {
      const response = await artworkApi.getUpcomingArtworks();
      set({ upcomingArtworks: response.data || [] });
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch upcoming artworks' });
    }
  },

  fetchCompletedArtworks: async () => {
    try {
      const response = await artworkApi.getCompletedArtworks();
      set({ completedArtworks: response.data || [] });
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch completed artworks' });
    }
  },

  fetchMyArtworks: async () => {
    try {
      const response = await artworkApi.getMyArtworks();
      set({ myArtworks: response.data || [] });
    } catch (error: any) {
      set({ error: error.message || 'Failed to fetch my artworks' });
    }
  },

  fetchArtworkById: async (id) => {
    set({ loading: true, error: null });
    try {
      const response = await artworkApi.getArtworkById(id);
      set({ loading: false, currentArtwork: response.data || null });
    } catch (error: any) {
      set({ loading: false, error: error.message || 'Failed to fetch artwork' });
    }
  },

  uploadArtwork: async (data, images) => {
    set({ loading: true, error: null });
    try {
      const response = await artworkApi.uploadArtwork(data, images);
      const { myArtworks } = get();
      set({ 
        loading: false, 
        myArtworks: response.data ? [...myArtworks, response.data] : myArtworks 
      });
      // Invalidate artwork caches
      const { invalidateCache } = await import('../api/axiosConfig');
      invalidateCache('artworks');
      toast.success('Artwork uploaded successfully!');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to upload artwork';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      throw error;
    }
  },

  updateArtwork: async (id, data, images) => {
    set({ loading: true, error: null });
    try {
      await artworkApi.updateArtwork(id, data, images);
      set({ loading: false });
      const { invalidateCache } = await import('../api/axiosConfig');
      invalidateCache('artworks');
      toast.success('Artwork updated successfully!');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to update artwork';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
    }
  },

  deleteArtwork: async (id) => {
    try {
      await artworkApi.deleteArtwork(id);
      const { myArtworks } = get();
      set({ myArtworks: myArtworks.filter(artwork => artwork.artworkId !== id) });
      const { invalidateCache } = await import('../api/axiosConfig');
      invalidateCache('artworks');
      toast.success('Artwork deleted successfully!');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to delete artwork';
      set({ error: errorMessage });
      toast.error(errorMessage);
    }
  },

  endAuction: async (id) => {
    try {
      await artworkApi.endAuction(id);
      const { invalidateCache } = await import('../api/axiosConfig');
      invalidateCache('artworks');
      toast.success('Auction ended successfully!');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to end auction';
      set({ error: errorMessage });
      toast.error(errorMessage);
    }
  },

  initiateTransaction: async (artworkId, upiId) => {
    try {
      await artworkApi.initiateTransaction(artworkId, upiId);
      // Refresh artworks to update the UI
      await get().fetchMyArtworks();
      toast.success('Transaction initiated successfully!');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to initiate transaction';
      set({ error: errorMessage });
      toast.error(errorMessage);
      throw error;
    }
  },

  clearError: () => set({ error: null }),
  clearCurrentArtwork: () => set({ currentArtwork: null })
}), { name: 'ArtworkStore' }));
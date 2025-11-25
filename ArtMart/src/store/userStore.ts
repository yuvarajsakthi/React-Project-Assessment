import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { userApi } from '../api/userApi';
import toast from 'react-hot-toast';

interface UserState {
  loading: boolean;
  error: string | null;
  updateArtistProfile: (data: any) => Promise<any>;
  updateBidderProfile: (data: any) => Promise<any>;
  clearError: () => void;
}

export const useUserStore = create<UserState>()(devtools((set) => ({
  loading: false,
  error: null,

  updateArtistProfile: async (data: any) => {
    set({ loading: true, error: null });
    try {
      const response = await userApi.updateArtistProfile(data);
      set({ loading: false });
      
      if (response.success) {
        toast.success('Profile updated successfully!');
        return response;
      } else {
        toast.error('Failed to update profile. Please try again.');
        return response;
      }
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to update profile. Please try again.';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      throw error;
    }
  },

  updateBidderProfile: async (data: any) => {
    set({ loading: true, error: null });
    try {
      const response = await userApi.updateBidderProfile(data);
      set({ loading: false });
      
      if (response.success) {
        toast.success('Profile updated successfully!');
        return response;
      } else {
        toast.error('Failed to update profile. Please try again.');
        return response;
      }
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to update profile. Please try again.';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      throw error;
    }
  },

  clearError: () => set({ error: null })
}), { name: 'UserStore' }));
import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { auctionNotificationApi } from '../api/auctionNotificationApi';
import toast from 'react-hot-toast';

interface NotificationState {
  loading: boolean;
  error: string | null;
  notifyMe: (artworkId: string) => Promise<boolean>;
  clearError: () => void;
}

export const useNotificationStore = create<NotificationState>()(devtools((set) => ({
  loading: false,
  error: null,

  notifyMe: async (artworkId: string) => {
    set({ loading: true, error: null });
    try {
      const response = await auctionNotificationApi.notifyMe(artworkId);
      set({ loading: false });
      
      if (response.success) {
        toast.success('You will be notified when this auction starts!');
        localStorage.setItem(`notify_${artworkId}`, 'true');
        return true;
      } else {
        toast.error('Failed to set notification. Please try again.');
        return false;
      }
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to set notification. Please try again.';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      return false;
    }
  },

  clearError: () => set({ error: null })
}), { name: 'NotificationStore' }));
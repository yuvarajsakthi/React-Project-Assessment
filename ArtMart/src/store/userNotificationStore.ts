import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { notificationApi } from '../api';
import toast from 'react-hot-toast';
import type { Notification } from '../types/notification';

interface UserNotificationState {
  notifications: Notification[];
  loading: boolean;
  error: string | null;
  fetchNotifications: () => Promise<void>;
  deleteNotification: (id: number) => Promise<void>;
  clearError: () => void;
}

export const useUserNotificationStore = create<UserNotificationState>()(devtools((set, get) => ({
  notifications: [],
  loading: false,
  error: null,

  fetchNotifications: async () => {
    set({ loading: true, error: null });
    try {
      const response = await notificationApi.getMyNotifications();
      set({ 
        loading: false, 
        notifications: response.success ? response.data || [] : [] 
      });
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to load notifications';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
    }
  },

  deleteNotification: async (id: number) => {
    try {
      await notificationApi.deleteNotification(id);
      const { notifications } = get();
      set({ notifications: notifications.filter(notif => notif.id !== id) });
      toast.success('Notification deleted');
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to delete notification';
      set({ error: errorMessage });
      toast.error(errorMessage);
    }
  },

  clearError: () => set({ error: null })
}), { name: 'UserNotificationStore' }));
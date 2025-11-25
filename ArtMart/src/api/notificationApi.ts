import api from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { Notification } from '../types/notification';
import type { ApiResponse } from '../types/auth';

export const notificationApi = {
  async getMyNotifications(): Promise<ApiResponse<Notification[]>> {
    const response = await api.get<ApiResponse<Notification[]>>(API_CONFIG.ENDPOINTS.NOTIFICATION.GET_ALL);
    return response.data;
  },

  async markAsRead(id: string): Promise<ApiResponse<boolean>> {
    const response = await api.put<ApiResponse<boolean>>(`${API_CONFIG.ENDPOINTS.NOTIFICATION.MARK_READ}/${id}`);
    return response.data;
  },

  async deleteNotification(id: number): Promise<ApiResponse<boolean>> {
    const response = await api.post<ApiResponse<boolean>>('/notifications/delete', { id });
    return response.data;
  }
};
import api from './axiosConfig';
import type { ApiResponse } from '../types/auth';

export const auctionNotificationApi = {
  async notifyMe(artworkId: string): Promise<ApiResponse<boolean>> {
    const response = await api.post<ApiResponse<boolean>>('/auction-notifications/notify-me', {
      artworkId: artworkId
    });
    return response.data;
  }
};
import api from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { ArtistDashboard, BidderDashboard } from '../types/dashboard';
import type { ApiResponse } from '../types/auth';

export const dashboardApi = {
  async getArtistDashboard(): Promise<ApiResponse<ArtistDashboard>> {
    const response = await api.get<ApiResponse<ArtistDashboard>>(API_CONFIG.ENDPOINTS.DASHBOARD.ARTIST);
    return response.data;
  },

  async getBidderDashboard(): Promise<ApiResponse<BidderDashboard>> {
    const response = await api.get<ApiResponse<BidderDashboard>>(API_CONFIG.ENDPOINTS.DASHBOARD.BIDDER);
    return response.data;
  }
};
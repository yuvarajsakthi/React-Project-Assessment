import api, { createFormData } from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { BidDto, PlaceBidRequest, ApiResponse } from '../types/artwork';

export const bidApi = {
  async placeBid(data: PlaceBidRequest): Promise<ApiResponse<BidDto>> {
    const formData = createFormData(data);
    const response = await api.post<ApiResponse<BidDto>>(API_CONFIG.ENDPOINTS.BID.PLACE, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async getBidsForArtwork(artworkId: string): Promise<ApiResponse<BidDto[]>> {
    const response = await api.post<ApiResponse<BidDto[]>>(API_CONFIG.ENDPOINTS.BID.ARTWORK_BIDS, { id: artworkId });
    return response.data;
  },

  async getMyBids(): Promise<ApiResponse<BidDto[]>> {
    const response = await api.get<ApiResponse<BidDto[]>>(API_CONFIG.ENDPOINTS.BID.MY_BIDS);
    return response.data;
  },

  async getHighestBid(artworkId: string): Promise<ApiResponse<BidDto>> {
    const response = await api.post<ApiResponse<BidDto>>(API_CONFIG.ENDPOINTS.BID.HIGHEST, { id: artworkId });
    return response.data;
  },

  async withdrawBid(bidId: string): Promise<ApiResponse<boolean>> {
    const response = await api.delete<ApiResponse<boolean>>(`/bids/${bidId}`);
    return response.data;
  }
};
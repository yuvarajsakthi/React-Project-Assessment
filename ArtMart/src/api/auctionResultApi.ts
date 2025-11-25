import api from './axiosConfig';
import type { BidDto } from '../types/artwork';
import type { ApiResponse } from '../types/auth';

export const auctionResultApi = {
  async getAuctionWinner(auctionId: string): Promise<ApiResponse<BidDto>> {
    const response = await api.get<ApiResponse<BidDto>>(`/auction-results/winner/${auctionId}`);
    return response.data;
  },

  async getMyWins(): Promise<ApiResponse<BidDto[]>> {
    const response = await api.get<ApiResponse<BidDto[]>>('/auction-results/my-wins');
    return response.data;
  },

  async getArtistWonAuctions(): Promise<ApiResponse<BidDto[]>> {
    const response = await api.get<ApiResponse<BidDto[]>>('/auction-results/artist-wins');
    return response.data;
  }
};
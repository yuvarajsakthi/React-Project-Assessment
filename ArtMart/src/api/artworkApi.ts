import api, { createFormData } from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { ArtworkDto, ArtworkDetailsDto, CreateArtworkRequest, ApiResponse } from '../types/artwork';

export const artworkApi = {
  async uploadArtwork(data: CreateArtworkRequest, images: File[]): Promise<ApiResponse<ArtworkDto>> {
    const formData = createFormData(data);
    images.forEach(image => formData.append('images', image));
    
    const response = await api.post<ApiResponse<ArtworkDto>>(API_CONFIG.ENDPOINTS.ARTWORK.UPLOAD, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async getMyArtworks(): Promise<ApiResponse<ArtworkDto[]>> {
    const response = await api.get<ApiResponse<ArtworkDto[]>>(API_CONFIG.ENDPOINTS.ARTWORK.MINE);
    return response.data;
  },

  async getActiveArtworks(): Promise<ApiResponse<ArtworkDto[]>> {
    const response = await api.get<ApiResponse<ArtworkDto[]>>(API_CONFIG.ENDPOINTS.ARTWORK.ACTIVE);
    return response.data;
  },

  async getUpcomingArtworks(): Promise<ApiResponse<ArtworkDto[]>> {
    const response = await api.get<ApiResponse<ArtworkDto[]>>(API_CONFIG.ENDPOINTS.ARTWORK.UPCOMING);
    return response.data;
  },

  async getCompletedArtworks(): Promise<ApiResponse<ArtworkDto[]>> {
    const response = await api.get<ApiResponse<ArtworkDto[]>>(API_CONFIG.ENDPOINTS.ARTWORK.COMPLETED);
    return response.data;
  },

  async getArtworkById(id: string): Promise<ApiResponse<ArtworkDetailsDto>> {
    const response = await api.post<ApiResponse<ArtworkDetailsDto>>(`${API_CONFIG.ENDPOINTS.ARTWORK.DETAILS}/details`, { id });
    return response.data;
  },

  async updateArtwork(id: string, data: CreateArtworkRequest, images?: File[]): Promise<ApiResponse<ArtworkDto>> {
    const formData = createFormData(data);
    if (images) {
      images.forEach(image => formData.append('images', image));
    }
    
    const response = await api.put<ApiResponse<ArtworkDto>>(`${API_CONFIG.ENDPOINTS.ARTWORK.UPDATE}/${id}`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async deleteArtwork(id: string): Promise<ApiResponse<boolean>> {
    const response = await api.delete<ApiResponse<boolean>>(`${API_CONFIG.ENDPOINTS.ARTWORK.DELETE}/${id}`);
    return response.data;
  },

  async endAuction(id: string): Promise<ApiResponse<boolean>> {
    const response = await api.patch<ApiResponse<boolean>>(`${API_CONFIG.ENDPOINTS.ARTWORK.END_AUCTION}/${id}/end`);
    return response.data;
  },

  async initiateTransaction(artworkId: string, upiId: string): Promise<ApiResponse<any>> {
    const response = await api.post<ApiResponse<any>>(`/transactions/initiate/${artworkId}`, { upiId });
    return response.data;
  },

  async getCategories(): Promise<ApiResponse<string[]>> {
    const response = await api.get<ApiResponse<string[]>>('/artworks/categories');
    return response.data;
  }
};
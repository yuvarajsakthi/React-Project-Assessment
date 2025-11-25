import api, { createFormData } from './axiosConfig';
import type { ApiResponse } from '../types/auth';

export interface UpdateArtistProfileRequest {
  firstName: string;
  lastName: string;
  galleryName?: string;
  phoneNumber?: string;
  upiId?: string;
  profileImage?: File;
}

export interface UpdateBidderProfileRequest {
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  upiId?: string;
  profileImage?: File;
}

export const userApi = {
  async updateArtistProfile(data: UpdateArtistProfileRequest): Promise<ApiResponse<any>> {
    const formData = createFormData(data);
    if (data.profileImage) {
      formData.append('profileImage', data.profileImage);
    }
    const response = await api.put<ApiResponse<any>>('/user/artist/profile', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  async updateBidderProfile(data: UpdateBidderProfileRequest): Promise<ApiResponse<any>> {
    const formData = createFormData(data);
    if (data.profileImage) {
      formData.append('profileImage', data.profileImage);
    }
    const response = await api.put<ApiResponse<any>>('/user/bidder/profile', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  }
};
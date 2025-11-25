import { bidApi } from '../api/bidApi';
import { invalidateCache } from '../api/axiosConfig';
import type { PlaceBidRequest } from '../types/artwork';
import toast from 'react-hot-toast';

export const bidService = {
  async placeBid(artworkId: string, bidAmount: number): Promise<boolean> {
    try {
      const request: PlaceBidRequest = {
        artworkId,
        bidAmount
      };

      // Set timeout for the request
      const timeoutPromise = new Promise((_, reject) => 
        setTimeout(() => reject(new Error('Request timeout')), 30000)
      );

      const response = await Promise.race([
        bidApi.placeBid(request),
        timeoutPromise
      ]) as any;
      
      if (response.success) {
        toast.success('Bid placed successfully!');
        
        // Invalidate artwork cache to force fresh data
        invalidateCache('/artworks');
        invalidateCache(artworkId);
        
        return true;
      } else {
        toast.error(response.message || 'Failed to place bid');
        return false;
      }
    } catch (error: any) {
      if (error.message === 'Request timeout') {
        toast.error('Request timed out. Your bid may have been placed successfully.');
      } else {
        const errorMessage = error.response?.data?.message || error.message || 'Failed to place bid';
        toast.error(errorMessage);
      }
      return false;
    }
  }
};
import { useBidStore } from '../store/bidStore';

export const useBid = () => {
  const {
    myBids,
    artworkBids,
    highestBids,
    loading,
    error,
    placeBid,
    fetchMyBids,
    fetchBidsForArtwork,
    fetchHighestBid,
    withdrawBid,
    clearError
  } = useBidStore();

  return {
    myBids,
    artworkBids,
    highestBids,
    loading,
    error,
    placeBid,
    getMyBids: fetchMyBids,
    getBidsForArtwork: fetchBidsForArtwork,
    getHighestBid: fetchHighestBid,
    withdrawBid,
    clearError,
  };
};
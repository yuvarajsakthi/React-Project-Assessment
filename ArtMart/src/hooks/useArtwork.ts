import { useArtworkStore } from '../store/artworkStore';

export const useArtwork = () => {
  const {
    activeArtworks,
    upcomingArtworks,
    completedArtworks,
    myArtworks,
    currentArtwork,
    loading,
    error,
    fetchActiveArtworks,
    fetchUpcomingArtworks,
    fetchCompletedArtworks,
    fetchMyArtworks,
    fetchArtworkById,
    uploadArtwork,
    updateArtwork,
    deleteArtwork,
    endAuction,
    clearError,
    clearCurrentArtwork
  } = useArtworkStore();

  return {
    activeArtworks,
    upcomingArtworks,
    completedArtworks,
    myArtworks,
    currentArtwork,
    loading,
    error,
    getActiveArtworks: fetchActiveArtworks,
    getUpcomingArtworks: fetchUpcomingArtworks,
    getCompletedArtworks: fetchCompletedArtworks,
    getMyArtworks: fetchMyArtworks,
    getArtworkById: fetchArtworkById,
    createArtwork: uploadArtwork,
    editArtwork: updateArtwork,
    removeArtwork: deleteArtwork,
    endArtworkAuction: endAuction,
    clearError,
    clearCurrentArtwork,
  };
};
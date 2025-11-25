import React, { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';
import { useArtworkStore } from '../../store/artworkStore';
import { formatCurrency } from '../../microcomponents/pipes/formatCurrency';
const ArtistDashboard: React.FC = () => {
  const { user } = useAuthStore();
  const { myArtworks: artworks, fetchMyArtworks } = useArtworkStore();
  const transactions: any[] = [];

  useEffect(() => {
    if (user?.userId) {
      fetchMyArtworks();

    }
  }, [user?.userId, fetchMyArtworks]);

  if (!(user as any)?.isArtist) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="alert alert-warning">
                <i className="bi bi-exclamation-triangle"></i>
                Access denied. This page is only available for artists.
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }

  const getArtworkStatus = (artwork: any) => {
    const now = new Date();
    const startTime = new Date(artwork.auctionStartTime);
    const endTime = new Date(artwork.auctionEndTime);
    
    if (now < startTime) {
      return 'Upcoming';
    } else if (now >= startTime && now <= endTime) {
      return 'Active';
    } else if (artwork.winnerId) {
      return 'Completed';
    } else {
      return 'Ended';
    }
  };

  const getArtworkStats = () => {
    const stats = {
      total: artworks.length,
      upcoming: artworks.filter(a => getArtworkStatus(a) === 'Upcoming').length,
      live: artworks.filter(a => getArtworkStatus(a) === 'Active').length,
      ended: artworks.filter(a => getArtworkStatus(a) === 'Ended').length,
      completed: artworks.filter(a => getArtworkStatus(a) === 'Completed').length
    };
    return stats;
  };

  const getTotalEarnings = () => {
    return transactions
      .filter(t => t.status === 'Completed')
      .reduce((sum, t) => sum + t.amount, 0);
  };

  const stats = getArtworkStats();
  const totalEarnings = getTotalEarnings();

  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <div className="d-flex align-items-center justify-content-center gap-3 mb-3">
                  <img 
                    src={user?.profileImage || '/uploads/default-avatar.jpg'} 
                    alt={`${user?.firstName} ${user?.lastName}`}
                    className="rounded-circle"
                    style={{ width: '80px', height: '80px', objectFit: 'cover' }}
                  />
                  <div className="text-start">
                    <h2 className="display-5 mb-1">Artist Dashboard</h2>
                    <p className="lead text-muted mb-1">Welcome back, {user?.firstName} {user?.lastName}!</p>
                    {user?.galleryName && (
                      <p className="text-muted mb-0">
                        <i className="bi bi-building me-2"></i>
                        {user.galleryName}
                      </p>
                    )}
                  </div>
                </div>
              </div>
            </div>
          </div>



          <div className="row g-4 mb-5">
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-palette"></i>
                </div>
                <h4>{stats.total}</h4>
                <p>Total Artworks</p>
              </div>
            </div>
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-broadcast"></i>
                </div>
                <h4>{stats.live}</h4>
                <p>Live Auctions</p>
              </div>
            </div>
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-clock"></i>
                </div>
                <h4>{stats.upcoming}</h4>
                <p>Upcoming</p>
              </div>
            </div>
          </div>
          <div className="row g-4">
            <div className="col-md-6">
              <div className="settings-card">
                <h4 className="mb-4">Quick Actions</h4>
                <div className="d-grid gap-3">
                  <Link to="/upload-artwork" className="btn btn-primary">
                    <i className="bi bi-plus-circle me-2"></i>Upload New Artwork
                  </Link>
                  <Link to="/my-artworks" className="btn btn-outline-primary">
                    <i className="bi bi-palette me-2"></i>Manage Artworks
                  </Link>
                  <Link to="/my-sales" className="btn btn-outline-success">
                    <i className="bi bi-receipt me-2"></i>View Sales History
                  </Link>
                </div>
              </div>
            </div>
            <div className="col-md-6">
              <div className="settings-card">
                <h4 className="mb-4">Active Auctions</h4>
                <div className="d-grid gap-2">
                  {artworks.filter(artwork => getArtworkStatus(artwork) === 'Active').slice(0, 5).map((artwork: any) => (
                    <div key={artwork.artworkId} className="d-flex align-items-center p-2 border rounded">
                      <img 
                        src={artwork.artworkImage || '/uploads/placeholder.jpg'} 
                        alt={artwork.title}
                        className="rounded me-3"
                        style={{ width: '40px', height: '40px', objectFit: 'cover' }}
                      />
                      <div className="flex-grow-1">
                        <div className="fw-bold text-truncate" style={{ maxWidth: '150px' }}>{artwork.title}</div>
                        <small className="text-success">Live Auction</small>
                      </div>
                      <div className="text-end">
                        <small className="text-success fw-bold">
                          {artwork.currentBid ? formatCurrency(artwork.currentBid) : formatCurrency(artwork.startingPrice)}
                        </small>
                        <div><small className="text-muted">{artwork.bidCount} bids</small></div>
                      </div>
                    </div>
                  ))}
                  {artworks.filter(artwork => getArtworkStatus(artwork) === 'Active').length === 0 && (
                    <p className="text-muted text-center py-3 mb-0">No active auctions. <Link to="/my-artworks">Manage your artworks</Link></p>
                  )}
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ArtistDashboard;
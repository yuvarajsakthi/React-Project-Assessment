import { useEffect, useState, useMemo } from 'react';
import { useParams } from 'react-router-dom';
import { useArtistStore } from '../../store/artistStore';
import { ArtworkCard } from '../../components';

const ArtistDetail = () => {
  const { artistId } = useParams<{ artistId: string }>();
  const { currentArtist: artist, loading, error, fetchArtistWithArtworks, clearError } = useArtistStore();
  const [filter, setFilter] = useState<'all' | 'active' | 'upcoming' | 'completed'>('all');

  useEffect(() => {
    if (artistId) {
      fetchArtistWithArtworks(artistId).catch(() => {});
    }
    return () => clearError();
  }, [artistId, fetchArtistWithArtworks, clearError]);

  const { filteredArtworks, stats } = useMemo(() => {
    if (!artist?.artworks) return { filteredArtworks: [], stats: { total: 0, active: 0, upcoming: 0, completed: 0 } };
    
    const now = Date.now();
    const stats = { total: artist.artworks.length, active: 0, upcoming: 0, completed: 0 };
    
    artist.artworks.forEach(artwork => {
      const startTime = new Date(artwork.auctionStartTime || Date.now()).getTime();
      const endTime = new Date(artwork.auctionEndTime || Date.now()).getTime();
      
      if (now >= startTime && now <= endTime) {
        stats.active++;
      } else if (now < startTime) {
        stats.upcoming++;
      } else {
        stats.completed++;
      }
    });
    
    const filteredArtworks = filter === 'all' 
      ? artist.artworks 
      : artist.artworks.filter(artwork => {
          const startTime = new Date(artwork.auctionStartTime || Date.now()).getTime();
          const endTime = new Date(artwork.auctionEndTime || Date.now()).getTime();
          
          switch (filter) {
            case 'active': return now >= startTime && now <= endTime;
            case 'upcoming': return now < startTime;
            case 'completed': return now > endTime;
            default: return true;
          }
        });
    
    return { filteredArtworks, stats };
  }, [artist?.artworks, filter]);

  if (loading) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="d-flex justify-content-center align-items-center" style={{ minHeight: '400px' }}>
            <div className="spinner-border text-primary" role="status">
              <span className="visually-hidden">Loading...</span>
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (error || !artist) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="alert alert-danger text-center" role="alert">
            <i className="bi bi-exclamation-triangle me-2"></i>
            {error || 'Artist not found'}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="main-content">
      {/* Artist Profile */}
      <div className="artist-profile-section pt-120 mb-60">
        <div className="container">
          <div className="row align-items-center">
            <div className="col-lg-4 col-md-5 mb-4 mb-md-0">
              <div className="artist-profile-img text-center">
                <div className="profile-image-wrapper mx-auto" style={{ width: '280px', height: '280px', position: 'relative' }}>
                  <img 
                    src={artist.profileImage || '/uploads/placeholder.jpg'} 
                    alt={artist.name || 'Artist'}
                    className="img-fluid rounded-circle w-100 h-100 shadow-lg"
                    style={{ objectFit: 'cover', border: '4px solid var(--primary-color)' }}
                  />
                </div>
              </div>
            </div>
            <div className="col-lg-8 col-md-7">
              <div className="artist-profile-content">
                <h1 className="display-4 mb-3 text-primary">{artist.name}</h1>
                
                {/* Artist Info */}
                <div className="artist-info mb-4">
                  {artist.galleryName && (
                    <div className="info-item d-flex align-items-center mb-3">
                      <i className="bi bi-building text-primary me-3" style={{ fontSize: '1.2rem' }}></i>
                      <div>
                        <strong className="text-dark">Gallery:</strong>
                        <span className="ms-2 text-muted">{artist.galleryName}</span>
                      </div>
                    </div>
                  )}
                  {artist.email && (
                    <div className="info-item d-flex align-items-center mb-3">
                      <i className="bi bi-envelope text-primary me-3" style={{ fontSize: '1.2rem' }}></i>
                      <div>
                        <strong className="text-dark">Email:</strong>
                        <span className="ms-2 text-muted">{artist.email}</span>
                      </div>
                    </div>
                  )}
                  {artist.phoneNumber && (
                    <div className="info-item d-flex align-items-center mb-3">
                      <i className="bi bi-telephone text-primary me-3" style={{ fontSize: '1.2rem' }}></i>
                      <div>
                        <strong className="text-dark">Phone:</strong>
                        <span className="ms-2 text-muted">{artist.phoneNumber}</span>
                      </div>
                    </div>
                  )}
                </div>

                {/* Stats Cards */}
                <div className="artist-stats">
                  <div className="row g-3">
                    <div className="col-6 col-md-3">
                      <div className="stat-card text-center p-3 bg-light rounded-3 border-0 shadow-sm">
                        <h3 className="mb-1 text-primary fw-bold">{stats.total}</h3>
                        <p className="mb-0 text-muted small">Total Artworks</p>
                      </div>
                    </div>
                    <div className="col-6 col-md-3">
                      <div className="stat-card text-center p-3 bg-light rounded-3 border-0 shadow-sm">
                        <h3 className="mb-1 text-success fw-bold">{stats.active}</h3>
                        <p className="mb-0 text-muted small">Active Auctions</p>
                      </div>
                    </div>
                    <div className="col-6 col-md-3">
                      <div className="stat-card text-center p-3 bg-light rounded-3 border-0 shadow-sm">
                        <h3 className="mb-1 text-warning fw-bold">{stats.upcoming}</h3>
                        <p className="mb-0 text-muted small">Upcoming</p>
                      </div>
                    </div>
                    <div className="col-6 col-md-3">
                      <div className="stat-card text-center p-3 bg-light rounded-3 border-0 shadow-sm">
                        <h3 className="mb-1 text-secondary fw-bold">{stats.completed}</h3>
                        <p className="mb-0 text-muted small">Completed</p>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Artworks Section */}
      <div className="artist-artworks-section mb-120">
        <div className="container">
          <div className="section-title text-center mb-5">
            <h2 className="display-5 mb-3">Artworks by {artist.name}</h2>
            <p className="text-muted">Discover the artistic journey through these carefully curated pieces</p>
          </div>
          
          {/* Filter Tabs */}
          <div className="filter-tabs mb-5">
            <div className="d-flex justify-content-center">
              <div className="btn-group shadow-sm" role="group">
                <button 
                  className={`btn px-4 py-2 ${filter === 'all' ? 'btn-primary' : 'btn-outline-primary'}`}
                  onClick={() => setFilter('all')}
                >
                  All <span className="badge bg-light text-dark ms-1">{stats.total}</span>
                </button>
                <button 
                  className={`btn px-4 py-2 ${filter === 'active' ? 'btn-primary' : 'btn-outline-primary'}`}
                  onClick={() => setFilter('active')}
                >
                  Active <span className="badge bg-light text-dark ms-1">{stats.active}</span>
                </button>
                <button 
                  className={`btn px-4 py-2 ${filter === 'upcoming' ? 'btn-primary' : 'btn-outline-primary'}`}
                  onClick={() => setFilter('upcoming')}
                >
                  Upcoming <span className="badge bg-light text-dark ms-1">{stats.upcoming}</span>
                </button>
                <button 
                  className={`btn px-4 py-2 ${filter === 'completed' ? 'btn-primary' : 'btn-outline-primary'}`}
                  onClick={() => setFilter('completed')}
                >
                  Completed <span className="badge bg-light text-dark ms-1">{stats.completed}</span>
                </button>
              </div>
            </div>
          </div>
          
          {/* Artworks Grid */}
          {filteredArtworks.length > 0 ? (
            <div className="row g-4 row-cols-xl-3 row-cols-lg-2 row-cols-md-2 row-cols-1">
              {filteredArtworks.map((artwork) => (
                <div key={artwork.artworkId} className="col">
                  <ArtworkCard artwork={artwork} />
                </div>
              ))}
            </div>
          ) : (
            <div className="empty-state text-center py-5">
              <div className="empty-icon mb-4">
                <i className="bi bi-palette" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
              </div>
              <h4 className="mb-3 text-dark">No {filter === 'all' ? '' : filter} artworks found</h4>
              <p className="text-muted mb-4 mx-auto" style={{ maxWidth: '400px' }}>
                This artist doesn't have any {filter === 'all' ? '' : filter} artworks at the moment. 
                Check back later for new additions.
              </p>
              {filter !== 'all' && (
                <button 
                  className="btn btn-outline-primary"
                  onClick={() => setFilter('all')}
                >
                  View All Artworks
                </button>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default ArtistDetail;
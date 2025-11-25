import { useState, useEffect } from 'react';
import { useArtworkStore } from '../../store/artworkStore';
import { ArtworkCard } from '../../components';
import CardSkeleton from '../../skeletons/CardSkeleton';

const Auction = () => {
  const { activeArtworks, upcomingArtworks, loading, fetchActiveArtworks, fetchUpcomingArtworks } = useArtworkStore();
  const [filteredArtworks, setFilteredArtworks] = useState<any[]>([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [searchKeyword, setSearchKeyword] = useState('');
  const [selectedStatus, setSelectedStatus] = useState<string[]>([]);
  const [sortBy, setSortBy] = useState('');
  const itemsPerPage = 6;

  useEffect(() => {
    fetchActiveArtworks();
    fetchUpcomingArtworks();
    
    // Auto-refresh every 10 seconds
    const interval = setInterval(() => {
      fetchActiveArtworks();
      fetchUpcomingArtworks();
    }, 10000);
    
    return () => clearInterval(interval);
  }, [fetchActiveArtworks, fetchUpcomingArtworks]);

  useEffect(() => {
    const allArtworks = [...activeArtworks, ...upcomingArtworks];
    let filtered = [...allArtworks];

    if (searchKeyword) {
      filtered = filtered.filter(artwork =>
        artwork.title?.toLowerCase().includes(searchKeyword.toLowerCase()) ||
        artwork.artistName?.toLowerCase().includes(searchKeyword.toLowerCase())
      );
    }

    if (selectedStatus.length > 0) {
      filtered = filtered.filter(artwork => selectedStatus.includes(artwork.status));
    }

    if (sortBy) {
      filtered.sort((a, b) => {
        switch (sortBy) {
          case 'price_low_high':
            return (a.currentBid || a.startingPrice) - (b.currentBid || b.startingPrice);
          case 'price_high_low':
            return (b.currentBid || b.startingPrice) - (a.currentBid || a.startingPrice);
          default:
            return 0;
        }
      });
    }

    setFilteredArtworks(filtered);
    setCurrentPage(1);
  }, [activeArtworks, upcomingArtworks, searchKeyword, selectedStatus, sortBy]);

  const totalPages = Math.ceil(filteredArtworks.length / itemsPerPage);
  const startIndex = (currentPage - 1) * itemsPerPage;
  const currentArtworks = filteredArtworks.slice(startIndex, startIndex + itemsPerPage);

  const handleStatusFilter = (status: string) => {
    setSelectedStatus(prev =>
      prev.includes(status) ? prev.filter(s => s !== status) : [...prev, status]
    );
  };

  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-5 mb-3">Art Auctions</h2>
                <p className="lead text-muted">Discover and bid on extraordinary artworks from talented artists</p>
              </div>
            </div>
          </div>
          
          <div className="row gy-5">
            <div className="col-xl-3 order-xl-1 order-2">
              <div className="settings-card">
                <h5 className="mb-3">Search Artwork</h5>
                <div className="mb-4">
                  <input
                    type="search"
                    value={searchKeyword}
                    onChange={(e) => setSearchKeyword(e.target.value)}
                    className="form-control"
                    placeholder="Search Artist or Artwork"
                  />
                </div>

                <h5 className="mb-3">Auction Status</h5>
                <div className="form-check mb-2">
                  <input
                    className="form-check-input"
                    type="checkbox"
                    id="liveAuction"
                    checked={selectedStatus.includes('Live')}
                    onChange={() => handleStatusFilter('Live')}
                  />
                  <label className="form-check-label" htmlFor="liveAuction">
                    Live Auction
                  </label>
                </div>
                <div className="form-check">
                  <input
                    className="form-check-input"
                    type="checkbox"
                    id="upcomingAuction"
                    checked={selectedStatus.includes('Upcoming')}
                    onChange={() => handleStatusFilter('Upcoming')}
                  />
                  <label className="form-check-label" htmlFor="upcomingAuction">
                    Upcoming Auction
                  </label>
                </div>
              </div>
            </div>

            <div className="col-xl-9 order-xl-2 order-1">
              <div className="d-flex justify-content-between align-items-center mb-4">
                <div>
                  <h6 className="text-muted mb-0">Showing {startIndex + 1} to {Math.min(startIndex + itemsPerPage, filteredArtworks.length)} of {filteredArtworks.length} results</h6>
                </div>
                <div>
                  <select
                    className="form-select"
                    value={sortBy}
                    onChange={(e) => setSortBy(e.target.value)}
                    style={{ width: '200px' }}
                  >
                    <option value="">Default Sorting</option>
                    <option value="price_low_high">Price: Low to High</option>
                    <option value="price_high_low">Price: High to Low</option>
                  </select>
                </div>
              </div>

              <div className="row g-4">
                {loading ? (
                  Array.from({ length: 6 }).map((_, index) => (
                    <div key={index} className="col-lg-4 col-md-6">
                      <CardSkeleton />
                    </div>
                  ))
                ) : currentArtworks.length > 0 ? (
                  currentArtworks.map((artwork) => (
                    <div key={artwork.artworkId} className="col-lg-4 col-md-6">
                      <ArtworkCard artwork={artwork} />
                    </div>
                  ))
                ) : (
                  <div className="col-12">
                    <div className="text-center py-5">
                      <i className="bi bi-palette" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                      <h4 className="mb-3 text-dark">No artworks found</h4>
                      <p className="text-muted">Try adjusting your search criteria or filters</p>
                    </div>
                  </div>
                )}
              </div>

              {totalPages > 1 && (
                <div className="d-flex justify-content-center mt-5">
                  <nav>
                    <ul className="pagination">
                      <li className={`page-item ${currentPage === 1 ? 'disabled' : ''}`}>
                        <button 
                          className="page-link" 
                          onClick={() => currentPage > 1 && setCurrentPage(currentPage - 1)}
                          disabled={currentPage === 1}
                        >
                          Previous
                        </button>
                      </li>
                      {Array.from({ length: totalPages }, (_, i) => i + 1).map((page) => (
                        <li key={page} className={`page-item ${page === currentPage ? 'active' : ''}`}>
                          <button className="page-link" onClick={() => setCurrentPage(page)}>
                            {page}
                          </button>
                        </li>
                      ))}
                      <li className={`page-item ${currentPage === totalPages ? 'disabled' : ''}`}>
                        <button 
                          className="page-link" 
                          onClick={() => currentPage < totalPages && setCurrentPage(currentPage + 1)}
                          disabled={currentPage === totalPages}
                        >
                          Next
                        </button>
                      </li>
                    </ul>
                  </nav>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Auction;
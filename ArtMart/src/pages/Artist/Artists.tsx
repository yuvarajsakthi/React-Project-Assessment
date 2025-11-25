import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useArtistStore } from '../../store/artistStore';
import CardSkeleton from '../../skeletons/CardSkeleton';
import LazyImg from '../../microcomponents/LazyImg/LazyImg';
const Artists = () => {
  const { artists, loading, error, fetchArtists } = useArtistStore();
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage] = useState(10);

  useEffect(() => {
    fetchArtists(true); // Force fresh fetch
  }, [fetchArtists]);

  const totalPages = Math.ceil(artists.length / itemsPerPage);
  const startIndex = (currentPage - 1) * itemsPerPage;
  const endIndex = startIndex + itemsPerPage;
  const currentArtists = artists.slice(startIndex, endIndex);

  const goToPage = (page: number) => {
    setCurrentPage(page);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };



  return (
    <div className="main-content">
      <div className="artist-grid-section mb-120 mt-120">
        <div className="container">
          <div className="row g-3 row-cols-xl-5 row-cols-lg-4 row-cols-md-3 row-cols-sm-2 row-cols-1 mt-1">
            {loading ? (
              Array.from({ length: 10 }).map((_, index) => (
                <div key={index} className="col">
                  <CardSkeleton />
                </div>
              ))
            ) : error ? (
              <div className="col-12">
                <div className="error-placeholder">Error: {error}</div>
              </div>
            ) : currentArtists.length > 0 ? (
              currentArtists.map((artist) => (
                <div 
                  key={artist.artistId} 
                  className="col"
                >
                  <div className="auction-card">
                    <div className="auction-card-img-wrap">
                      <div className="card-img">
                        <Link to={`/artists/${artist.artistId}`}>
                          <LazyImg 
                            src={artist.profileImage || '/uploads/placeholder.jpg'} 
                            alt={artist.name}
                            placeholder='/uploads/placeholder.jpg'
                          />
                        </Link>
                      </div>
                    </div>
                    <div className="auction-card-content">
                      <h6>
                        <Link to={`/artists/${artist.artistId}`}>
                          {artist.name}
                        </Link>
                      </h6>
                      <span>{artist.nationality || artist.birthYear || 'Artist'}</span>
                    </div>
                  </div>
                </div>
              ))
            ) : (
              <div className="col-12">
                <div className="no-data-placeholder">No artists found</div>
              </div>
            )}
          </div>

          {totalPages > 1 && (
            <div className="row">
              <div className="col-lg-12">
                <div className="page-navigation-area d-flex flex-wrap align-items-center justify-content-between">
                  <div className="prev-next-btn">
                    <button
                      onClick={() => currentPage > 1 && goToPage(currentPage - 1)}
                      disabled={currentPage === 1}
                      className={currentPage === 1 ? 'disabled' : ''}
                    >
                      <i className="bi bi-chevron-left"></i>
                      prev
                    </button>
                  </div>
                  <ul className="pagination">
                    {Array.from({ length: totalPages }, (_, i) => i + 1).map((page) => (
                      <li key={page} className={page === currentPage ? 'active' : ''}>
                        <button onClick={() => goToPage(page)}>
                          {page}
                        </button>
                      </li>
                    ))}
                  </ul>
                  <div className="prev-next-btn">
                    <button
                      onClick={() => currentPage < totalPages && goToPage(currentPage + 1)}
                      disabled={currentPage === totalPages}
                      className={currentPage === totalPages ? 'disabled' : ''}
                    >
                      next
                      <i className="bi bi-chevron-left"></i>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default Artists;
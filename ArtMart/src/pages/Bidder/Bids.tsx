import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useBid } from '../../hooks/useBid';



const Bids: React.FC = () => {
  const { myBids, loading, error, getMyBids, clearError } = useBid();
  const [activeTab, setActiveTab] = useState<'active' | 'won' | 'lost'>('active');

  useEffect(() => {
    getMyBids();
  }, []);

  // Categorize bids based on auction status and winning status
  const activeBids = myBids.filter(bid => {
    const auctionEnded = bid.auctionEndTime ? new Date(bid.auctionEndTime) < new Date() : false;
    return !auctionEnded; // Show bids for ongoing auctions
  });
  
  const wonBids = myBids.filter(bid => {
    const auctionEnded = bid.auctionEndTime ? new Date(bid.auctionEndTime) < new Date() : false;
    return bid.isWinningBid === true && auctionEnded;
  });
  
  const lostBids = myBids.filter(bid => {
    return bid.isWinningBid === false;
  });
  


  const getBidsForTab = () => {
    switch (activeTab) {
      case 'active': return activeBids;
      case 'won': return wonBids;
      case 'lost': return lostBids;
      default: return [];
    }
  };

  if (loading) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="loading-spinner">Loading bids...</div>
        </div>
      </div>
    );
  }

  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-lg-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-5 mb-3">My Bids</h2>
                <p className="lead text-muted">Track all your bidding activity and auction results</p>
              </div>

              {error && (
                <div className="alert alert-danger alert-dismissible fade show" role="alert">
                  <i className="bi bi-exclamation-triangle me-2"></i>
                  {error}
                  <button type="button" className="btn-close" onClick={clearError}></button>
                </div>
              )}

              {/* Tab Navigation */}
              <div className="d-flex justify-content-center mb-5">
                <div className="btn-group shadow-sm" role="group">
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'active' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('active')}
                  >
                    Active Bids <span className="badge bg-light text-dark ms-1">{activeBids.length}</span>
                  </button>
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'won' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('won')}
                  >
                    Won Auctions <span className="badge bg-light text-dark ms-1">{wonBids.length}</span>
                  </button>
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'lost' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('lost')}
                  >
                    Lost Bids <span className="badge bg-light text-dark ms-1">{lostBids.length}</span>
                  </button>
                </div>
              </div>

              {/* Bids Content */}
              <div className="row g-4">
                {loading ? (
                  <div className="col-12">
                    <div className="text-center py-5">
                      <div className="spinner-border text-primary" role="status">
                        <span className="visually-hidden">Loading...</span>
                      </div>
                    </div>
                  </div>
                ) : getBidsForTab().length === 0 ? (
                  <div className="col-12">
                    <div className="text-center py-5">
                      <i className="bi bi-hammer" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                      <h4 className="mb-3 text-dark">No {activeTab} bids</h4>
                      <p className="text-muted mb-4">
                        {activeTab === 'active' && "You don't have any active bids."}
                        {activeTab === 'won' && "You haven't won any auctions yet."}
                        {activeTab === 'lost' && "No lost bids to show."}
                      </p>
                      <Link to="/auction" className="btn btn-primary">Browse Auctions</Link>
                    </div>
                  </div>
                ) : (
                  getBidsForTab().map(bid => (
                    <div key={bid.bidId} className="col-lg-6">
                      <div className="settings-card h-100">
                        <div className="d-flex justify-content-between align-items-start mb-3">
                          <h5 className="mb-0">{bid.artworkTitle}</h5>
                          <span className={`status-badge ${
                            activeTab === 'active' ? 'active' : 
                            activeTab === 'won' ? 'winning' : 'outbid'
                          }`}>
                            {activeTab === 'active' && 'Leading'}
                            {activeTab === 'won' && 'Won'}
                            {activeTab === 'lost' && 'Outbid'}
                          </span>
                        </div>
                        
                        <div className="mb-3">
                          <div className="row g-2">
                            <div className="col-6">
                              <small className="text-muted">Your Bid</small>
                              <div className="fw-bold text-success">₹{bid.bidAmount.toLocaleString('en-IN')}</div>
                            </div>
                            <div className="col-6">
                              <small className="text-muted">Bid Time</small>
                              <div>{new Date(bid.bidTime).toLocaleDateString()}</div>
                            </div>
                            {bid.auctionEndTime && (
                              <div className="col-12">
                                <small className="text-muted">Auction End</small>
                                <div>{new Date(bid.auctionEndTime).toLocaleString()}</div>
                              </div>
                            )}
                            <div className="col-12">
                              <small className="text-muted">Status</small>
                              <div>
                                {activeTab === 'active' && 'Currently winning'}
                                {activeTab === 'won' && (
                                  <span className="text-success">
                                    <i className="bi bi-check-circle me-1"></i>
                                    Auction Won
                                  </span>
                                )}
                                {activeTab === 'lost' && 'Bid was outbid'}
                              </div>
                            </div>

                          </div>
                        </div>

                        <div className="text-center">
                          {activeTab === 'active' && (
                            <div className="alert alert-success py-2 mb-3">
                              <i className="bi bi-trophy me-2"></i>Leading Bid
                            </div>
                          )}
                          {activeTab === 'won' && (
                            <>
                              <div className={`alert ${(bid.isPaymentCompleted !== false) ? 'alert-success' : 'alert-warning'} py-2 mb-3`}>
                                <i className={`bi ${(bid.isPaymentCompleted !== false) ? 'bi-check-circle' : 'bi-credit-card'} me-2`}></i>
                                {(bid.isPaymentCompleted !== false) ? 'Payment Completed' : 'Payment Required'}
                              </div>
                              {bid.isPaymentCompleted === false && (
                                <Link 
                                  to={`/my-purchases`}
                                  className="btn btn-primary btn-sm"
                                >
                                  <i className="bi bi-credit-card me-1"></i>Make Payment
                                </Link>
                              )}
                            </>
                          )}
                          {activeTab === 'lost' && (
                            <div className="alert alert-warning py-2 mb-0">
                              <i className="bi bi-x-circle me-2"></i>Bid Lost
                            </div>
                          )}
                        </div>
                      </div>
                    </div>
                  ))
                )}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Bids;
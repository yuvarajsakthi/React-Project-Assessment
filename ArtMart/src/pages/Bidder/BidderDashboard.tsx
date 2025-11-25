import React, { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';
import { useBidStore } from '../../store/bidStore';
import { formatCurrency } from '../../microcomponents/pipes/formatCurrency';
const BidderDashboard: React.FC = () => {
  const { user } = useAuthStore();
  const { myBids, fetchMyBids } = useBidStore();
  const transactions: any[] = [];

  useEffect(() => {
    if (user?.userId) {
      fetchMyBids();
    }
  }, [user?.userId, fetchMyBids]);

  if (!(user as any)?.isBidder) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="alert alert-warning">
                <i className="bi bi-exclamation-triangle"></i>
                Access denied. This page is only available for bidders.
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }

  const getBidStats = () => {
    const stats = {
      total: myBids.length,
      won: myBids.filter(b => {
        const auctionEnded = b.auctionEndTime ? new Date(b.auctionEndTime) < new Date() : false;
        return b.isWinningBid && auctionEnded;
      }).length,
      active: myBids.filter(b => !b.isWinningBid && new Date() < new Date(b.auctionEndTime || '')).length,
      lost: myBids.filter(b => !b.isWinningBid && new Date() >= new Date(b.auctionEndTime || '')).length
    };
    return stats;
  };

  const stats = getBidStats();
  const pendingTransactions = transactions.filter(t => t.status === 'Pending');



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
                    <h2 className="display-5 mb-1">Bidder Dashboard</h2>
                    <p className="lead text-muted mb-1">Welcome back, {user?.firstName} {user?.lastName}!</p>
                    <p className="text-muted mb-0">
                      <i className="bi bi-person-badge me-2"></i>
                      Art Enthusiast & Collector
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>



          <div className="row g-4 mb-5">
            <div className="col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-hammer"></i>
                </div>
                <h4>{stats.total}</h4>
                <p>Total Bids</p>
              </div>
            </div>
            <div className="col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-trophy"></i>
                </div>
                <h4>{stats.won}</h4>
                <p>Won Auctions</p>
              </div>
            </div>
          </div>
          <div className="row g-4">
            <div className="col-md-6">
              <div className="settings-card">
                <h4 className="mb-4">Quick Actions</h4>
                <div className="d-grid gap-3">
                  <Link to="/art-catalog" className="btn btn-primary">
                    <i className="bi bi-search me-2"></i>Browse Artworks
                  </Link>
                  <Link to="/my-bids" className="btn btn-outline-primary">
                    <i className="bi bi-hammer me-2"></i>View My Bids
                  </Link>
                  <Link to="/my-purchases" className="btn btn-outline-info">
                    <i className="bi bi-credit-card me-2"></i>Payment History
                  </Link>
                </div>
              </div>
            </div>
            <div className="col-md-6">
              <div className="settings-card">
                <h4 className="mb-4">Pending Payments</h4>
                {pendingTransactions.length > 0 ? (
                  <div className="d-grid gap-2">
                    {pendingTransactions.slice(0, 3).map((transaction: any) => (
                      <div key={transaction.transactionId} className="d-flex justify-content-between align-items-center p-2 border rounded">
                        <div>
                          <strong className="d-block">{transaction.artworkTitle}</strong>
                          <small className="text-muted">Amount: {formatCurrency(transaction.amount)}</small>
                        </div>
                        <Link to="/my-purchases" className="btn btn-sm btn-primary">
                          Pay Now
                        </Link>
                      </div>
                    ))}
                    {pendingTransactions.length > 3 && (
                      <Link to="/my-purchases" className="btn btn-outline-primary btn-sm">
                        View All ({pendingTransactions.length})
                      </Link>
                    )}
                  </div>
                ) : (
                  <p className="text-muted mb-0">No pending payments</p>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>


    </div>
  );
};

export default BidderDashboard;
import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { transactionApi, artworkApi } from '../../api';
import type { TransactionDto } from '../../types/transaction';
import type { BidDto } from '../../types/artwork';
import { showToast } from '../../utils/toast';
import { useTransactionUpdates } from '../../hooks/useTransactionUpdates';
const MySales: React.FC = () => {
  const [activeTab, setActiveTab] = useState<'history' | 'pending'>('pending');
  const [transactions, setTransactions] = useState<TransactionDto[]>([]);
  const [wonAuctions, setWonAuctions] = useState<BidDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [initiatingTransaction, setInitiatingTransaction] = useState<string | null>(null);
  const [upiId, setUpiId] = useState('');
  const [showUpiModal, setShowUpiModal] = useState<string | null>(null);

  useTransactionUpdates();

  useEffect(() => {
    fetchData();
  }, []);

  useEffect(() => {
    // Listen for transaction updates and refresh data
    const handleTransactionUpdate = () => {
      fetchData();
    };
    
    window.addEventListener('transactionUpdated', handleTransactionUpdate);
    
    return () => {
      window.removeEventListener('transactionUpdated', handleTransactionUpdate);
    };
  }, []);

  const fetchData = async () => {
    try {
      const [salesResponse, artworksResponse] = await Promise.all([
        transactionApi.getMySales(),
        artworkApi.getMyArtworks()
      ]);
      
      if (salesResponse.success) {
        setTransactions(salesResponse.data || []);
      }
      
      if (artworksResponse.success) {
        // Get artworks that are ended/completed with winners but no transaction yet
        const existingTransactionArtworks = (salesResponse.data || []).map(t => t.artworkId);
        const wonArtworks = (artworksResponse.data || []).filter(artwork => 
          (artwork.status === 'Ended' || artwork.status === 'Completed') &&
          artwork.currentBid && artwork.currentBid > artwork.startingPrice &&
          !existingTransactionArtworks.includes(artwork.artworkId)
        );
        
        // Convert to BidDto format for consistency
        const wonAuctionData = wonArtworks.map(artwork => ({
          bidId: `${artwork.artworkId}-winner`,
          artworkId: artwork.artworkId,
          artworkTitle: artwork.title,
          bidAmount: artwork.currentBid || artwork.startingPrice,
          bidderName: 'Winner',
          bidTime: artwork.auctionEndTime,
          auctionEndTime: artwork.auctionEndTime,
          isWinningBid: true
        }));
        
        setWonAuctions(wonAuctionData);
      }
    } catch (error) {
      showToast.error('Failed to fetch sales data');
    } finally {
      setLoading(false);
    }
  };

  const handleInitiateTransaction = async (artworkId: string) => {
    if (!upiId.trim()) {
      showToast.error('Please enter your UPI ID');
      return;
    }

    setInitiatingTransaction(artworkId);
    try {
      const response = await artworkApi.initiateTransaction(artworkId, upiId);
      if (response.success) {
        showToast.success('Transaction initiated successfully!');
        setShowUpiModal(null);
        setUpiId('');
        await fetchData(); // Refresh data
      }
    } catch (error) {
      showToast.error('Failed to initiate transaction');
    } finally {
      setInitiatingTransaction(null);
    }
  };



  const downloadInvoice = async (transactionId: string) => {
    try {
      const blob = await transactionApi.downloadInvoice(transactionId);
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `invoice-${transactionId}.pdf`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);
    } catch (error) {
      showToast.error('Failed to download invoice');
    }
  };

  if (loading) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="loading-spinner">Loading sales...</div>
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
                <h2 className="display-5 mb-3">My Sales</h2>
                <p className="lead text-muted">Manage your artwork sales and transactions</p>
              </div>

              {/* Tab Navigation */}
              <div className="d-flex justify-content-center mb-5">
                <div className="btn-group shadow-sm" role="group">
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'pending' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('pending')}
                  >
                    Won Auctions <span className="badge bg-light text-dark ms-1">{wonAuctions.length}</span>
                  </button>
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'history' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('history')}
                  >
                    Sales History <span className="badge bg-light text-dark ms-1">{transactions.length}</span>
                  </button>
                </div>
              </div>

              {/* Won Auctions Tab */}
              {activeTab === 'pending' && (
                <div className="row g-4">
                  {wonAuctions.length === 0 ? (
                    <div className="col-12">
                      <div className="text-center py-5">
                        <i className="bi bi-trophy" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                        <h4 className="mb-3 text-dark">No won auctions pending</h4>
                        <p className="text-muted">No auctions require transaction initiation at this time.</p>
                      </div>
                    </div>
                  ) : (
                    wonAuctions.map(win => (
                      <div key={win.bidId} className="col-lg-6">
                        <div className="settings-card h-100">
                          <div className="d-flex justify-content-between align-items-start mb-3">
                            <h5 className="mb-0">{win.artworkTitle}</h5>
                            <span className="status-badge outbid">Action Required</span>
                          </div>
                          
                          <div className="mb-3">
                            <div className="row g-2">
                              <div className="col-6">
                                <small className="text-muted">Winning Bid</small>
                                <div className="fw-bold text-success">₹{win.bidAmount.toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Your Earnings (90%)</small>
                                <div className="fw-bold text-success">₹{(win.bidAmount * 0.9).toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Status</small>
                                <div>Auction Won - Payment Pending</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Auction End</small>
                                <div>{new Date(win.auctionEndTime || '').toLocaleDateString()}</div>
                              </div>
                            </div>
                          </div>

                          <div className="text-center">
                            <button 
                              className="btn btn-primary"
                              onClick={() => setShowUpiModal(win.artworkId)}
                              disabled={initiatingTransaction === win.artworkId}
                            >
                              <i className="bi bi-credit-card me-2"></i>
                              {initiatingTransaction === win.artworkId ? 'Initiating...' : 'Initiate Transaction'}
                            </button>
                          </div>
                        </div>
                      </div>
                    ))
                  )}
                </div>
              )}

              {/* Sales History Tab */}
              {activeTab === 'history' && (
                <div className="row g-4">
                  {transactions.length === 0 ? (
                    <div className="col-12">
                      <div className="text-center py-5">
                        <i className="bi bi-receipt" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                        <h4 className="mb-3 text-dark">No sales history available</h4>
                        <p className="text-muted mb-4">Start selling your artwork to build your sales history!</p>
                        <Link to="/upload-artwork" className="btn btn-primary">Upload Artwork</Link>
                      </div>
                    </div>
                  ) : (
                    transactions.map(transaction => (
                      <div key={transaction.transactionId} className="col-lg-6">
                        <div className="settings-card h-100">
                          <div className="d-flex justify-content-between align-items-start mb-3">
                            <h5 className="mb-0">{transaction.artworkTitle}</h5>
                            <span className={`status-badge ${transaction.status?.toLowerCase() === 'completed' ? 'winning' : 'outbid'}`}>
                              {transaction.status || 'Pending'}
                            </span>
                          </div>
                          
                          <div className="mb-3">
                            <div className="row g-2">
                              <div className="col-6">
                                <small className="text-muted">Sale Amount</small>
                                <div className="fw-bold text-success">₹{transaction.amount.toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Your Earnings (90%)</small>
                                <div className="fw-bold text-success">₹{(transaction.amount * 0.9).toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Buyer</small>
                                <div>{transaction.buyerName}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Invoice</small>
                                <div>{transaction.invoiceNumber}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Sale Date</small>
                                <div>{transaction.transactionDateFormatted}</div>
                              </div>
                              {transaction.upiId && (
                                <div className="col-6">
                                  <small className="text-muted">Payment Method</small>
                                  <div>UPI ({transaction.upiId})</div>
                                </div>
                              )}
                            </div>
                          </div>

                          <div className="text-center">
                            {transaction.status === 'Completed' ? (
                              <>
                                <div className="alert alert-success py-2 mb-3">
                                  <i className="bi bi-check-circle me-2"></i>Payment Received
                                </div>
                                <button 
                                  className="btn btn-outline-primary btn-sm"
                                  onClick={() => downloadInvoice(transaction.transactionId)}
                                >
                                  <i className="bi bi-download me-1"></i>Download Invoice
                                </button>
                              </>
                            ) : (
                              <div className="alert alert-warning py-2 mb-0">
                                <i className="bi bi-clock me-2"></i>Awaiting Payment
                              </div>
                            )}
                          </div>
                        </div>
                      </div>
                    ))
                  )}
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* UPI Modal */}
      {showUpiModal && (
        <div className="modal-overlay" onClick={() => setShowUpiModal(null)}>
          <div className="modal-content" onClick={e => e.stopPropagation()}>
            <div className="modal-header">
              <h3>Initiate Transaction</h3>
              <button className="close-btn" onClick={() => setShowUpiModal(null)}>&times;</button>
            </div>
            <div className="modal-body">
              <p>Enter your UPI ID to initiate the transaction for the buyer:</p>
              <div className="form-group">
                <label htmlFor="upiId">Your UPI ID *</label>
                <input
                  type="text"
                  id="upiId"
                  value={upiId}
                  onChange={(e) => setUpiId(e.target.value)}
                  placeholder="yourname@upi"
                  className="form-control"
                />
              </div>
            </div>
            <div className="modal-footer">
              <button className="secondary-btn" onClick={() => setShowUpiModal(null)}>Cancel</button>
              <button 
                className="primary-btn" 
                onClick={() => handleInitiateTransaction(showUpiModal)}
                disabled={!upiId.trim() || initiatingTransaction === showUpiModal}
              >
                {initiatingTransaction === showUpiModal ? 'Initiating...' : 'Initiate Transaction'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default MySales;
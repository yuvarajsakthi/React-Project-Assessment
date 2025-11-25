import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { transactionApi } from '../../api';
import type { TransactionDto } from '../../types/transaction';
import PaymentModal from '../../components/PaymentModal';
import { showToast } from '../../utils/toast';
import { useTransactionUpdates } from '../../hooks/useTransactionUpdates';
const MyPurchases: React.FC = () => {
  const [activeTab, setActiveTab] = useState<'payments' | 'history'>('payments');
  const [transactions, setTransactions] = useState<TransactionDto[]>([]);
  const [pendingPayments, setPendingPayments] = useState<TransactionDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTransaction, setSelectedTransaction] = useState<TransactionDto | null>(null);
  const [showPaymentModal, setShowPaymentModal] = useState(false);

  useTransactionUpdates();

  useEffect(() => {
    fetchPurchases();
  }, []);

  useEffect(() => {
    // Listen for transaction updates and refresh data
    const handleTransactionUpdate = () => {
      fetchPurchases();
    };
    
    window.addEventListener('transactionUpdated', handleTransactionUpdate);
    
    return () => {
      window.removeEventListener('transactionUpdated', handleTransactionUpdate);
    };
  }, []);

  const fetchPurchases = async () => {
    try {
      const purchasesResponse = await transactionApi.getMyPurchases();
      
      if (purchasesResponse.success) {
        const allTransactions = purchasesResponse.data || [];
        // Separate completed and pending transactions
        const completedTransactions = allTransactions.filter(t => t.status === 'Completed');
        const pendingTransactions = allTransactions.filter(t => t.status === 'Pending');
        
        setTransactions(completedTransactions);
        setPendingPayments(pendingTransactions);
      }
    } catch (error) {
      showToast.error('Failed to fetch purchases');
    } finally {
      setLoading(false);
    }
  };

  const handlePaymentClick = (transaction: TransactionDto) => {
    setSelectedTransaction(transaction);
    setShowPaymentModal(true);
  };

  const handlePaymentSuccess = () => {
    setShowPaymentModal(false);
    setSelectedTransaction(null);
    fetchPurchases(); // Refresh the list
    showToast.success('Payment confirmed successfully!');
  };

  const downloadReceipt = async (transactionId: string, artworkTitle?: string) => {
    try {
      const blob = await transactionApi.downloadReceipt(transactionId);
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `${(artworkTitle || 'artwork').replace(/[^a-zA-Z0-9]/g, '_')}_receipt.pdf`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);
      showToast.success('Receipt download started');
    } catch (error) {
      console.error('Download error:', error);
      showToast.error('Failed to download receipt');
    }
  };

  const downloadArtwork = async (artworkId: string, artworkTitle?: string) => {
    try {
      const blob = await transactionApi.downloadArtwork(artworkId);
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `${(artworkTitle || 'artwork').replace(/[^a-zA-Z0-9]/g, '_')}_artwork.zip`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);
      showToast.success('Artwork download started');
    } catch (error) {
      console.error('Download error:', error);
      showToast.error('Failed to download artwork');
    }
  };

  if (loading) {
    return (
      <div className="main-content">
        <div className="container">
          <div className="loading-spinner">Loading purchases...</div>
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
                <h2 className="display-5 mb-3">My Payments</h2>
                <p className="lead text-muted">Manage your artwork purchases and payments</p>
              </div>

              {/* Tab Navigation */}
              <div className="d-flex justify-content-center mb-5">
                <div className="btn-group shadow-sm" role="group">
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'payments' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('payments')}
                  >
                    Pending Payments <span className="badge bg-light text-dark ms-1">{pendingPayments.length}</span>
                  </button>
                  <button 
                    className={`btn px-4 py-2 ${activeTab === 'history' ? 'btn-primary' : 'btn-outline-primary'}`}
                    onClick={() => setActiveTab('history')}
                  >
                    Purchase History <span className="badge bg-light text-dark ms-1">{transactions.length}</span>
                  </button>
                </div>
              </div>



              {/* Pending Payments Tab */}
              {activeTab === 'payments' && (
                <div className="row g-4">
                  {pendingPayments.length === 0 ? (
                    <div className="col-12">
                      <div className="text-center py-5">
                        <i className="bi bi-credit-card" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                        <h4 className="mb-3 text-dark">No pending payments</h4>
                        <p className="text-muted">All your payments are up to date!</p>
                      </div>
                    </div>
                  ) : (
                    pendingPayments.map(transaction => (
                      <div key={transaction.transactionId} className="col-lg-6">
                        <div className="settings-card h-100">
                          <div className="d-flex justify-content-between align-items-start mb-3">
                            <h5 className="mb-0">{transaction.artworkTitle}</h5>
                            <span className="status-badge outbid">
                              Payment Required
                            </span>
                          </div>
                          
                          <div className="mb-3">
                            <div className="row g-2">
                              <div className="col-6">
                                <small className="text-muted">Amount</small>
                                <div className="fw-bold text-success">₹{transaction.amount.toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Invoice</small>
                                <div className="fw-bold">{transaction.invoiceNumber}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Transaction Date</small>
                                <div>{transaction.transactionDateFormatted}</div>
                              </div>
                              {transaction.paymentDeadlineFormatted && (
                                <div className="col-6">
                                  <small className="text-muted">Payment Deadline</small>
                                  <div className={transaction.isPaymentOverdue ? 'text-danger fw-bold' : ''}>
                                    {transaction.paymentDeadlineFormatted}
                                  </div>
                                </div>
                              )}
                              <div className="col-12">
                                <small className="text-muted">Seller UPI</small>
                                <div className="fw-bold">{transaction.upiId}</div>
                              </div>
                            </div>
                          </div>

                          <div className="text-center">
                            {!transaction.isPaymentOverdue ? (
                              <button 
                                className="btn btn-primary"
                                onClick={() => handlePaymentClick(transaction)}
                              >
                                <i className="bi bi-credit-card me-2"></i>Confirm Payment
                              </button>
                            ) : (
                              <div className="alert alert-danger py-2 mb-0">
                                <i className="bi bi-exclamation-triangle me-2"></i>Payment overdue - Contact support
                              </div>
                            )}
                          </div>
                        </div>
                      </div>
                    ))
                  )}
                </div>
              )}

              {/* Purchase History Tab */}
              {activeTab === 'history' && (
                <div className="row g-4">
                  {transactions.length === 0 ? (
                    <div className="col-12">
                      <div className="text-center py-5">
                        <i className="bi bi-bag-check" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                        <h4 className="mb-3 text-dark">No completed purchases yet</h4>
                        <p className="text-muted mb-4">Start bidding on amazing artworks to build your collection!</p>
                        <Link to="/auction" className="btn btn-primary">Browse Auctions</Link>
                      </div>
                    </div>
                  ) : (
                    transactions.map(transaction => (
                      <div key={transaction.transactionId} className="col-lg-6">
                        <div className="settings-card h-100">
                          <div className="d-flex justify-content-between align-items-start mb-3">
                            <h5 className="mb-0">{transaction.artworkTitle}</h5>
                            <span className="status-badge winning">
                              Completed
                            </span>
                          </div>
                          
                          <div className="mb-3">
                            <div className="row g-2">
                              <div className="col-6">
                                <small className="text-muted">Amount</small>
                                <div className="fw-bold text-success">₹{transaction.amount.toLocaleString('en-IN')}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Invoice</small>
                                <div className="fw-bold">{transaction.invoiceNumber}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Purchase Date</small>
                                <div>{transaction.transactionDateFormatted}</div>
                              </div>
                              <div className="col-6">
                                <small className="text-muted">Seller</small>
                                <div>{transaction.sellerName}</div>
                              </div>
                            </div>
                          </div>

                          <div className="text-center">
                            <div className="alert alert-success py-2 mb-3">
                              <i className="bi bi-check-circle me-2"></i>Payment Completed
                            </div>
                            <div className="d-flex gap-2 justify-content-center">
                              <button 
                                className="btn btn-outline-primary btn-sm"
                                onClick={() => downloadReceipt(transaction.transactionId, transaction.artworkTitle)}
                              >
                                <i className="bi bi-receipt me-1"></i>Receipt
                              </button>
                              <button 
                                className="btn btn-primary btn-sm"
                                onClick={() => downloadArtwork(transaction.artworkId, transaction.artworkTitle)}
                              >
                                <i className="bi bi-download me-1"></i>Artwork
                              </button>
                            </div>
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

      {showPaymentModal && selectedTransaction && (
        <PaymentModal
          transaction={selectedTransaction}
          onClose={() => setShowPaymentModal(false)}
          onSuccess={handlePaymentSuccess}
        />
      )}
    </div>
  );
};

export default MyPurchases;
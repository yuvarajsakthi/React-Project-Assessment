import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import { useArtworkStore } from '../../store/artworkStore';
import { ArtworkCard } from '../../components';
const MyArtworks: React.FC = () => {

  const { myArtworks: artworks, loading, error, updateArtwork, deleteArtwork, endAuction, initiateTransaction, fetchMyArtworks } = useArtworkStore();
  const [filter, setFilter] = useState('all');
  const [editingArtwork, setEditingArtwork] = useState<any>(null);
  const [initiatingTransaction, setInitiatingTransaction] = useState<any>(null);



  useEffect(() => {
    fetchMyArtworks();
    
    // Auto-refresh every 10 seconds for real-time updates
    const interval = setInterval(() => {
      fetchMyArtworks();
    }, 10000);
    
    return () => clearInterval(interval);
  }, [fetchMyArtworks]);

  const getArtworkStatus = (artwork: any) => {
    const now = new Date();
    const startTime = new Date(artwork.auctionStartTime);
    const endTime = new Date(artwork.auctionEndTime);
    
    if (now < startTime) return 'Upcoming';
    if (now >= startTime && now <= endTime) return 'Active';
    if (artwork.winnerId) return 'Completed';
    return 'Ended';
  };

  const filteredArtworks = artworks.filter(artwork => {
    if (filter === 'all') return true;
    return getArtworkStatus(artwork).toLowerCase() === filter.toLowerCase();
  });

  const handleEndAuction = async (artworkId: string) => {
    toast((t) => (
      <div>
        <p>Are you sure you want to end this auction?</p>
        <div className="d-flex gap-2 mt-2">
          <button
            className="btn btn-sm btn-danger"
            onClick={() => {
              toast.dismiss(t.id);
              endAuction(artworkId);
            }}
          >
            Yes, End Auction
          </button>
          <button
            className="btn btn-sm btn-secondary"
            onClick={() => toast.dismiss(t.id)}
          >
            Cancel
          </button>
        </div>
      </div>
    ), { duration: Infinity });
  };

  const handleDeleteArtwork = async (artworkId: string) => {
    toast((t) => (
      <div>
        <p>Are you sure you want to delete this artwork? This action cannot be undone.</p>
        <div className="d-flex gap-2 mt-2">
          <button
            className="btn btn-sm btn-danger"
            onClick={() => {
              toast.dismiss(t.id);
              deleteArtwork(artworkId);
            }}
          >
            Yes, Delete
          </button>
          <button
            className="btn btn-sm btn-secondary"
            onClick={() => toast.dismiss(t.id)}
          >
            Cancel
          </button>
        </div>
      </div>
    ), { duration: Infinity });
  };

  const handleUpdateArtwork = async (artworkData: any) => {
    await updateArtwork(editingArtwork.artworkId, artworkData);
    setEditingArtwork(null);
  };

  const handleInitiateTransaction = async (artwork: any) => {
    setInitiatingTransaction(artwork);
  };

  const handleTransactionSubmit = async (upiId: string) => {
    try {
      await initiateTransaction(initiatingTransaction.artworkId, upiId);
      setInitiatingTransaction(null);
      fetchMyArtworks(); // Refresh artworks
    } catch (error) {
      // Error handled in store
    }
  };



  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-5 mb-3">My Artworks</h2>
                <p className="lead text-muted">Manage your artwork collection and auctions</p>
              </div>
            </div>
          </div>

          <div className="row mb-5">
            <div className="col-md-6">
              <div className="settings-card">
                <label className="form-label">Filter by Status:</label>
                <select 
                  className="form-select"
                  value={filter}
                  onChange={(e) => setFilter(e.target.value)}
                >
                  <option value="all">All Artworks</option>
                  <option value="upcoming">Upcoming</option>
                  <option value="active">Active</option>
                  <option value="ended">Ended</option>
                  <option value="completed">Completed</option>
                </select>
              </div>
            </div>
            <div className="col-md-6 d-flex align-items-end justify-content-end">
              <Link to="/upload-artwork" className="btn btn-primary">
                <i className="bi bi-plus-circle me-2"></i>Upload New Artwork
              </Link>
            </div>
          </div>

          {error && (
            <div className="alert alert-danger">
              <i className="bi bi-exclamation-triangle"></i>
              {error}
            </div>
          )}

          {loading ? (
            <div className="text-center py-5">
              <div className="spinner-border text-primary" role="status">
                <span className="visually-hidden">Loading...</span>
              </div>
            </div>
          ) : filteredArtworks.length > 0 ? (
            <div className="row g-4">
              {filteredArtworks.map((artwork) => (
                <div key={artwork.artworkId} className="col-lg-4 col-md-6">
                  <ArtworkCard
                    artwork={artwork}
                    showActions={true}
                    onEdit={setEditingArtwork}
                    onDelete={handleDeleteArtwork}
                    onEndAuction={handleEndAuction}
                    onInitiateTransaction={handleInitiateTransaction}
                  />
                </div>
              ))}
            </div>
          ) : (
            <div className="text-center py-5">
              <i className="bi bi-palette" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
              <h4 className="mb-3 text-dark">No artworks found</h4>
              <p className="text-muted mb-4">
                {filter === 'all' 
                  ? "You haven't uploaded any artworks yet." 
                  : `No artworks with status "${filter}" found.`}
              </p>
              <Link to="/upload-artwork" className="btn btn-primary">
                <i className="bi bi-plus-circle me-2"></i>Upload Your First Artwork
              </Link>
            </div>
          )}
        </div>
      </div>

      {/* Edit Modal */}
      {editingArtwork && (
        <div className="modal show d-block" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog modal-lg">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Edit Artwork</h5>
                <button 
                  type="button" 
                  className="btn-close"
                  onClick={() => setEditingArtwork(null)}
                ></button>
              </div>
              <div className="modal-body">
                <EditArtworkForm 
                  artwork={editingArtwork}
                  onSave={handleUpdateArtwork}
                  onCancel={() => setEditingArtwork(null)}
                />
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Transaction Initiation Modal */}
      {initiatingTransaction && (
        <div className="modal show d-block" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Initiate Transaction</h5>
                <button 
                  type="button" 
                  className="btn-close"
                  onClick={() => setInitiatingTransaction(null)}
                ></button>
              </div>
              <div className="modal-body">
                <TransactionForm 
                  artwork={initiatingTransaction}
                  onSubmit={handleTransactionSubmit}
                  onCancel={() => setInitiatingTransaction(null)}
                />
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

const TransactionForm: React.FC<{
  artwork: any;
  onSubmit: (upiId: string) => void;
  onCancel: () => void;
}> = ({ artwork, onSubmit, onCancel }) => {
  const [upiId, setUpiId] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(upiId);
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className="mb-3">
        <h6>Artwork: {artwork.title}</h6>
        <p className="text-muted">Final Bid: ₹{(artwork.currentBid || artwork.startingPrice).toLocaleString('en-IN')}</p>
      </div>
      <div className="mb-3">
        <label className="form-label">Your UPI ID</label>
        <input
          type="text"
          className="form-control"
          value={upiId}
          onChange={(e) => setUpiId(e.target.value)}
          placeholder="yourname@paytm"
          required
        />
        <div className="form-text">Enter your UPI ID to receive payment from the buyer</div>
      </div>
      <div className="d-flex justify-content-end gap-2">
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Cancel
        </button>
        <button type="submit" className="btn btn-success">
          Initiate Transaction
        </button>
      </div>
    </form>
  );
};

const EditArtworkForm: React.FC<{
  artwork: any;
  onSave: (data: any) => void;
  onCancel: () => void;
}> = ({ artwork, onSave, onCancel }) => {
  const [formData, setFormData] = useState({
    title: artwork.title || '',
    description: artwork.description || '',
    startingPrice: artwork.startingPrice || 0,
    auctionStartTime: artwork.auctionStartTime ? new Date(artwork.auctionStartTime).toISOString().slice(0, 16) : '',
    auctionEndTime: artwork.auctionEndTime ? new Date(artwork.auctionEndTime).toISOString().slice(0, 16) : ''
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSave(formData);
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className="mb-3">
        <label className="form-label">Title</label>
        <input
          type="text"
          className="form-control"
          value={formData.title}
          onChange={(e) => setFormData({...formData, title: e.target.value})}
          required
        />
      </div>
      <div className="mb-3">
        <label className="form-label">Description</label>
        <textarea
          className="form-control"
          rows={3}
          value={formData.description}
          onChange={(e) => setFormData({...formData, description: e.target.value})}
          required
        />
      </div>
      <div className="mb-3">
        <label className="form-label">Starting Price (₹)</label>
        <input
          type="number"
          className="form-control"
          value={formData.startingPrice}
          onChange={(e) => setFormData({...formData, startingPrice: parseFloat(e.target.value) || 0})}
          min="1"
          step="0.01"
          required
        />
      </div>
      <div className="row">
        <div className="col-md-6">
          <div className="mb-3">
            <label className="form-label">Auction Start</label>
            <input
              type="datetime-local"
              className="form-control"
              value={formData.auctionStartTime}
              onChange={(e) => setFormData({...formData, auctionStartTime: e.target.value})}
              required
            />
          </div>
        </div>
        <div className="col-md-6">
          <div className="mb-3">
            <label className="form-label">Auction End</label>
            <input
              type="datetime-local"
              className="form-control"
              value={formData.auctionEndTime}
              onChange={(e) => setFormData({...formData, auctionEndTime: e.target.value})}
              required
            />
          </div>
        </div>
      </div>
      <div className="d-flex justify-content-end gap-2">
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Cancel
        </button>
        <button type="submit" className="btn btn-primary">
          Save Changes
        </button>
      </div>
    </form>
  );
};

export default MyArtworks;
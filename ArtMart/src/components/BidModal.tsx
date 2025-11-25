import React, { useState } from 'react';
import { type ArtworkDto } from '../types/artwork';
import { formatCurrency } from '../microcomponents/pipes/formatCurrency';
import { useCountdown } from '../hooks/useCountdown';

interface BidModalProps {
  isOpen: boolean;
  onClose: () => void;
  artwork: ArtworkDto;
  onPlaceBid: (amount: number) => Promise<void>;
  isLoading?: boolean;
}

export const BidModal: React.FC<BidModalProps> = ({
  isOpen,
  onClose,
  artwork,
  onPlaceBid,
  isLoading = false
}) => {
  const [bidAmount, setBidAmount] = useState<string>('');
  const [error, setError] = useState<string>('');

  if (!isOpen) return null;

  const currentBid = artwork.currentBid || artwork.startingPrice;
  const minimumBid = currentBid + 100; // Minimum increment of ₹100
  const timeLeft = useCountdown(artwork.auctionEndTime);
  const timeRemaining = timeLeft.days > 0 ? `${timeLeft.days}d ${timeLeft.hours}h remaining` : 
    timeLeft.hours > 0 ? `${timeLeft.hours}h ${timeLeft.minutes}m remaining` : 
    `${timeLeft.minutes}m remaining`;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    const amount = parseFloat(bidAmount);
    if (isNaN(amount) || amount < minimumBid) {
      setError(`Bid must be at least ${formatCurrency(minimumBid)}`);
      return;
    }

    try {
      await onPlaceBid(amount);
      setBidAmount('');
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to place bid');
    }
  };

  return (
    <>
      <div className="modal fade show d-block" tabIndex={-1}>
        <div className="modal-dialog modal-dialog-centered">
          <div className="modal-content">
            <div className="modal-header">
              <h5 className="modal-title">Place Your Bid</h5>
              <button 
                type="button" 
                className="btn-close" 
                onClick={onClose}
              ></button>
            </div>

            <div className="modal-body">
              <div className="mb-3">
                <div className="d-flex align-items-center">
                  {artwork.artworkImage && (
                    <img
                      src={artwork.artworkImage}
                      alt={artwork.title}
                      className="rounded me-3"
                      style={{ width: '60px', height: '60px', objectFit: 'cover' }}
                    />
                  )}
                  <div>
                    <h6 className="mb-1">{artwork.title}</h6>
                    <small className="text-muted">by {artwork.artistName}</small>
                    <div><small className="text-success">{timeRemaining}</small></div>
                  </div>
                </div>
              </div>

              <div className="row mb-3">
                <div className="col-6">
                  <div className="text-center p-2 bg-light rounded">
                    <small className="text-muted">Current Bid</small>
                    <div className="fw-bold">{formatCurrency(currentBid)}</div>
                  </div>
                </div>
                <div className="col-6">
                  <div className="text-center p-2 bg-light rounded">
                    <small className="text-muted">Total Bids</small>
                    <div className="fw-bold">{artwork.bidCount}</div>
                  </div>
                </div>
              </div>
              
              <div className="alert alert-info py-2">
                <small>Minimum bid: {formatCurrency(minimumBid)}</small>
              </div>

              <form id="bidForm" onSubmit={handleSubmit}>
                <div className="mb-3">
                  <label className="form-label">Your Bid Amount</label>
                  <div className="input-group">
                    <span className="input-group-text">₹</span>
                    <input
                      type="number"
                      className="form-control"
                      value={bidAmount}
                      onChange={(e) => setBidAmount(e.target.value)}
                      placeholder={minimumBid.toString()}
                      min={minimumBid}
                      step="100"
                      required
                    />
                  </div>
                  {error && (
                    <div className="text-danger mt-1">
                      <small>{error}</small>
                    </div>
                  )}
                </div>

                <div className="mb-3">
                  <small className="text-muted">Quick options:</small>
                  <div className="d-flex gap-2 mt-1">
                    {[minimumBid, minimumBid + 500, minimumBid + 1000].map((amount) => (
                      <button
                        key={amount}
                        type="button"
                        onClick={() => setBidAmount(amount.toString())}
                        className="btn btn-outline-primary btn-sm"
                      >
                        {formatCurrency(amount)}
                      </button>
                    ))}
                  </div>
                </div>
              </form>

            </div>
            <div className="modal-footer">
              <button 
                type="button" 
                className="btn btn-secondary" 
                onClick={onClose}
              >
                Cancel
              </button>
              <button 
                type="submit" 
                className="btn btn-primary"
                form="bidForm"
                disabled={isLoading}
              >
                {isLoading ? 'Placing...' : 'Place Bid'}
              </button>
            </div>
          </div>
        </div>
      </div>
      <div className="modal-backdrop fade show"></div>
    </>
  );
};
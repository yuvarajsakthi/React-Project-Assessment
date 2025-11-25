import React, { useState, useMemo, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';
import type { ArtworkDto } from '../types/artwork';
import { useCountdown } from '../hooks/useCountdown';
import { useAuthStore } from '../store/authStore';
import { useNotificationStore } from '../store/notificationStore';
import { bidService } from '../services/bidService';
import { connect, joinAuctionGroup, leaveAuctionGroup, onLiveBidUpdate, onTransactionInitiated } from '../services/signalRService';
import { BidModal } from './BidModal';
import LazyImg from '../microcomponents/LazyImg/LazyImg';
import { APP_ROUTES } from '../config/constants';


interface ArtworkCardProps {
  artwork: ArtworkDto;
  onPlaceBid?: (artworkId: string, amount: number) => Promise<void>;
  onEdit?: (artwork: ArtworkDto) => void;
  onDelete?: (artworkId: string) => void;
  onEndAuction?: (artworkId: string) => void;
  onInitiateTransaction?: (artwork: ArtworkDto) => void;
  onArtworkUpdate?: (updatedArtwork: Partial<ArtworkDto>) => void;
  showActions?: boolean;
}

const ArtworkCard: React.FC<ArtworkCardProps> = ({ 
  artwork, 
  onPlaceBid,
  onEdit,
  onDelete,
  onEndAuction,
  onInitiateTransaction,
  onArtworkUpdate,
  showActions = false
}) => {
  const [showBidModal, setShowBidModal] = useState(false);
  const [isPlacingBid, setIsPlacingBid] = useState(false);
  const [currentImageIndex, setCurrentImageIndex] = useState(0);
  const [isNotified, setIsNotified] = useState(() => 
    localStorage.getItem(`notify_${artwork.artworkId}`) === 'true'
  );
  const [localArtwork, setLocalArtwork] = useState(artwork);

  const timeLeft = useCountdown(localArtwork.auctionEndTime);
  const { isAuthenticated, user } = useAuthStore();
  const { notifyMe } = useNotificationStore();
  const navigate = useNavigate();

  useEffect(() => {
    setLocalArtwork(artwork);
  }, [artwork]);

  const connectToSignalR = async () => {
    const connected = await connect();
    if (connected) {
      await joinAuctionGroup(artwork.artworkId);
      
      onLiveBidUpdate((update: any) => {
        if (update.artworkId === artwork.artworkId || update.ArtworkId === artwork.artworkId) {
          setLocalArtwork(prev => ({
            ...prev,
            currentBid: update.currentBid || update.CurrentBid,
            bidCount: update.bidCount || update.BidCount
          }));
          
          if (onArtworkUpdate) {
            onArtworkUpdate({
              currentBid: update.currentBid || update.CurrentBid,
              bidCount: update.bidCount || update.BidCount
            });
          }
        }
      });

      // Setup global transaction listener
      onTransactionInitiated((transaction: any) => {
        toast.success(`Payment required for ${transaction.artworkTitle || transaction.ArtworkTitle}`);
        window.dispatchEvent(new CustomEvent('transactionUpdated', { detail: transaction }));
        
        const transactionArtworkId = transaction.artworkId || transaction.ArtworkId;
        if (transactionArtworkId === artwork.artworkId) {
          setLocalArtwork(prev => ({
            ...prev,
            status: 'Completed'
          }));
          
          if (onArtworkUpdate) {
            onArtworkUpdate({ status: 'Completed' });
          }
        }
      });
    }
  };

  const images = useMemo(() => {
    const imageList = [localArtwork.artworkImage];
    if (localArtwork.additionalImages) {
      try {
        const metadata = JSON.parse(localArtwork.imageMetadata || '[]');
        metadata.forEach((_: any, index: number) => {
          if (index > 0) { // Skip first image as it's already in artworkImage
            imageList.push(`data:image/jpeg;base64,${localArtwork.additionalImages}`);
          }
        });
      } catch (e) { }
    }
    return imageList.filter(Boolean);
  }, [localArtwork.artworkImage, localArtwork.additionalImages, localArtwork.imageMetadata]);

  const nextImage = () => {
    setCurrentImageIndex((prev) => (prev + 1) % images.length);
  };

  const prevImage = () => {
    setCurrentImageIndex((prev) => (prev - 1 + images.length) % images.length);
  };

  const getArtworkStatus = () => {
    if (localArtwork.status !== undefined && localArtwork.status !== null) {
      const statusMap: Record<number | string, string> = {
        0: 'Upcoming', 'Upcoming': 'Upcoming',
        1: 'Live', 'Live': 'Live', 'Active': 'Live',
        2: 'Ended', 'Ended': 'Ended',
        3: 'Completed', 'Completed': 'Completed'
      };
      return statusMap[localArtwork.status] || 'Unknown';
    }
    
    const now = new Date();
    const startTime = new Date(localArtwork.auctionStartTime);
    const endTime = new Date(localArtwork.auctionEndTime);
    
    if (now < startTime) return 'Upcoming';
    if (now >= startTime && now <= endTime) return 'Live';
    return 'Ended';
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      minimumFractionDigits: 0
    }).format(price);
  };

  const handleBidClick = () => {
    if (!isAuthenticated) {
      navigate(APP_ROUTES.LOGIN);
      return;
    }
    if (!user?.isBidder) {
      toast.error('Only bidders can place bids');
      return;
    }
    setShowBidModal(true);
  };

  const handleBidSubmit = async (amount: number) => {
    setIsPlacingBid(true);
    try {
      await connectToSignalR();
      const success = await bidService.placeBid(localArtwork.artworkId, amount);
      if (success) {
        setShowBidModal(false);
        setLocalArtwork(prev => ({
          ...prev,
          currentBid: amount,
          bidCount: prev.bidCount + 1
        }));
        
        if (onPlaceBid) {
          await onPlaceBid(localArtwork.artworkId, amount);
        }
      }
    } finally {
      setIsPlacingBid(false);
    }
  };

  const handleNotifyMe = async () => {
    if (!isAuthenticated) {
      navigate(APP_ROUTES.LOGIN);
      return;
    }
    
    const success = await notifyMe(artwork.artworkId);
    if (success) {
      setIsNotified(true);
    }
  };

  const getStatusBadge = () => {
    const statusText = getArtworkStatus();
    
    const config: Record<string, { class: string; text: string }> = {
      'Upcoming': { class: 'upcoming', text: 'Upcoming' },
      'Live': { class: 'live', text: 'Live' },
      'Ended': { class: 'sold-out', text: 'Ended' },
      'Completed': { class: 'sold-out', text: 'Completed' }
    };
    const statusConfig = config[statusText] || { class: '', text: 'Unknown' };

    return (
      <div className="batch">
        <span className={statusConfig.class}>
          {statusConfig.text}
        </span>
      </div>
    );
  };

  const getCountdownTimer = () => {
    const statusText = getArtworkStatus();
    
    if (statusText !== 'Live' && statusText !== 'Upcoming') {
      return null;
    }

    return (
      <div className="bg-primary text-white px-2 py-2 text-center border-0" style={{ fontSize: '0.85rem' }}>
        <div className="d-flex justify-content-center align-items-center gap-2">
          <i className="bi bi-clock me-1"></i>
          {timeLeft.days > 0 && (
            <span className="fw-bold">{timeLeft.days}d</span>
          )}
          <span className="fw-bold">{timeLeft.hours.toString().padStart(2, '0')}h</span>
          <span className="fw-bold">{timeLeft.minutes.toString().padStart(2, '0')}m</span>
          <span className="fw-bold">{timeLeft.seconds.toString().padStart(2, '0')}s</span>
        </div>
      </div>
    );
  };

  return (
    <>
      <div className="auction-card h-100">
        <div className="auction-card-img-wrap">
          <div className="card-img">
            <LazyImg 
              src={images[currentImageIndex] || '/uploads/placeholder.jpg'}
              alt={artwork.title}
              eager={true}
              preload={true}
            />
            
            {images.length > 1 && (
              <>
                <button 
                  className="btn btn-sm btn-dark position-absolute top-50 start-0 translate-middle-y ms-2"
                  onClick={prevImage}
                  style={{ opacity: 0.7, zIndex: 2 }}
                >
                  <i className="bi bi-chevron-left"></i>
                </button>
                <button 
                  className="btn btn-sm btn-dark position-absolute top-50 end-0 translate-middle-y me-2"
                  onClick={nextImage}
                  style={{ opacity: 0.7, zIndex: 2 }}
                >
                  <i className="bi bi-chevron-right"></i>
                </button>
                <div className="position-absolute bottom-0 start-50 translate-middle-x mb-2">
                  <div className="d-flex gap-1">
                    {images.map((_, index) => (
                      <div
                        key={index}
                        className={`rounded-circle ${index === currentImageIndex ? 'bg-white' : 'bg-white bg-opacity-50'}`}
                        style={{ width: '8px', height: '8px', cursor: 'pointer' }}
                        onClick={() => setCurrentImageIndex(index)}
                      />
                    ))}
                  </div>
                </div>
              </>
            )}
            
            {getStatusBadge()}
          </div>
        </div>
        {getCountdownTimer()}
        
        <div className="auction-card-content d-flex flex-column">
          <h6>{artwork.title}</h6>
          <p className="text-muted small mb-2">by {artwork.artistName || 'Unknown Artist'}</p>
          {artwork.description && (
            <p className="text-muted small mb-2" style={{ fontSize: '0.85rem', lineHeight: '1.3' }}>
              {artwork.description.length > 80 ? `${artwork.description.substring(0, 80)}...` : artwork.description}
            </p>
          )}
          
          {getArtworkStatus() === 'Completed' && artwork.winnerName ? (
            <div className="mb-2">
              <div className="alert alert-success py-2 mb-2">
                <i className="bi bi-trophy-fill me-2"></i>
                <strong>Won by {artwork.winnerName}</strong>
              </div>
              <div className="row">
                <div className="col-6">
                  <small className="text-muted">Winning Bid</small>
                  <div className="fw-bold text-success">
                    {localArtwork.currentBid ? formatPrice(localArtwork.currentBid) : 'N/A'}
                  </div>
                </div>
                <div className="col-6">
                  <small className="text-muted">Starting Price</small>
                  <div className="fw-bold">{formatPrice(artwork.startingPrice)}</div>
                </div>
              </div>
            </div>
          ) : (
            <div className="row mb-2">
              <div className="col-6">
                <small className="text-muted">Current Bid</small>
                <div className="fw-bold text-success">
                  {localArtwork.currentBid ? formatPrice(localArtwork.currentBid) : 'Not Bidded'}
                </div>
              </div>
              <div className="col-6">
                <small className="text-muted">Starting Price</small>
                <div className="fw-bold">{formatPrice(localArtwork.startingPrice)}</div>
              </div>
            </div>
          )}
          
          <div className="mb-2">
            <small className="text-muted d-block">Category: <span className="text-dark">{artwork.category}</span></small>
            <small className="text-muted d-block">Start: <span className="text-dark">{artwork.auctionStartTimeFormatted || new Date(artwork.auctionStartTime).toLocaleDateString('en-IN')}</span></small>
            <small className="text-muted d-block">End: <span className="text-dark">{artwork.auctionEndTimeFormatted || new Date(artwork.auctionEndTime).toLocaleDateString('en-IN')}</span></small>
          </div>
          
          {showActions && user?.isArtist && (() => {
            const statusText = getArtworkStatus();
            
            return (
              <div className="d-flex gap-2 mb-2">
                {statusText === 'Upcoming' && onEdit && (
                  <button className="btn btn-outline-primary btn-sm" onClick={() => onEdit(artwork)}>
                    <i className="bi bi-pencil"></i>
                  </button>
                )}
                {statusText === 'Upcoming' && onDelete && (
                  <button className="btn btn-outline-danger btn-sm" onClick={() => onDelete(artwork.artworkId)}>
                    <i className="bi bi-trash"></i>
                  </button>
                )}
                {statusText === 'Live' && onEndAuction && (
                  <button className="btn btn-warning btn-sm" onClick={() => onEndAuction(artwork.artworkId)}>
                    <i className="bi bi-stop-circle"></i>
                  </button>
                )}
                {statusText === 'Ended' && onInitiateTransaction && localArtwork.bidCount > 0 && (
                  <button className="btn btn-success btn-sm" onClick={() => onInitiateTransaction(artwork)}>
                    <i className="bi bi-credit-card"></i>
                  </button>
                )}
              </div>
            );
          })()}
          
          <div className="mt-auto">
            {(() => {
              const statusText = getArtworkStatus();
              
              if (statusText === 'Upcoming' && user?.isBidder) {
                return (
                  <button 
                    className={`btn w-100 ${isNotified ? 'btn-success' : 'btn-outline-primary'}`} 
                    onClick={handleNotifyMe}
                    disabled={isNotified}
                  >
                    <i className={`bi ${isNotified ? 'bi-check-circle' : 'bi-bell'} me-2`}></i>
                    {isNotified ? 'Notification Set' : 'Notify Me'}
                  </button>
                );
              } else if (statusText === 'Live' && user?.isBidder) {
                return (
                  <button className="btn btn-success w-100" onClick={handleBidClick}>
                    <i className="bi bi-hammer me-2"></i>Place Bid
                  </button>
                );
              }
              return null;
            })()
            }
          </div>
        </div>
      </div>

      {showBidModal && (
        <BidModal
          isOpen={showBidModal}
          onClose={() => setShowBidModal(false)}
          artwork={localArtwork}
          onPlaceBid={handleBidSubmit}
          isLoading={isPlacingBid}
        />
      )}
    </>
  );
};

export default ArtworkCard;
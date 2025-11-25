import React, { useState } from 'react';
import { useTransactionStore } from '../store/transactionStore';
import type { TransactionDto } from '../types/transaction';

interface PaymentModalProps {
  transaction: TransactionDto;
  onClose: () => void;
  onSuccess: () => void;
}

const PaymentModal: React.FC<PaymentModalProps> = ({ transaction, onClose, onSuccess }) => {
  const [step, setStep] = useState<'details' | 'otp'>('details');
  const [upiId, setUpiId] = useState('');
  const [otpCode, setOtpCode] = useState('');
  const [, setOtpSent] = useState(false);
  const { loading, sendPaymentOtp, confirmPayment } = useTransactionStore();

  const handleSendOtp = async () => {
    if (!upiId.trim()) {
      return;
    }

    const success = await sendPaymentOtp(transaction.transactionId, transaction.buyerName);
    if (success) {
      setOtpSent(true);
      setStep('otp');
    }
  };

  const handleConfirmPayment = async () => {
    if (!otpCode.trim()) {
      return;
    }

    const success = await confirmPayment({
      transactionId: transaction.transactionId,
      upiId: upiId.trim(),
      otpCode: otpCode.trim()
    });

    if (success) {
      onSuccess();
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content payment-modal" onClick={e => e.stopPropagation()}>
        <div className="modal-header">
          <h3>Confirm Payment</h3>
          <button className="close-btn" onClick={onClose}>&times;</button>
        </div>

        <div className="modal-body">
          <div className="transaction-summary">
            <h4>{transaction.artworkTitle}</h4>
            <div className="summary-details">
              <div className="detail-row">
                <span>Amount:</span>
                <strong>₹{transaction.amount.toLocaleString('en-IN')}</strong>
              </div>
              <div className="detail-row">
                <span>Invoice:</span>
                <span>{transaction.invoiceNumber}</span>
              </div>
              <div className="detail-row">
                <span>Seller:</span>
                <span>{transaction.sellerName}</span>
              </div>
            </div>
          </div>

          {step === 'details' && (
            <div className="payment-form">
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
                <small className="form-text">
                  Enter your UPI ID (e.g., 9876543210@ybl, yourname@paytm)
                </small>
              </div>

              <div className="payment-instructions">
                <h5>Payment Instructions:</h5>
                <ol>
                  <li>Enter your UPI ID above</li>
                  <li>Click "Send OTP" to receive verification code</li>
                  <li>Complete the payment using your UPI app</li>
                  <li>Enter the OTP to confirm payment</li>
                </ol>
              </div>
            </div>
          )}

          {step === 'otp' && (
            <div className="otp-form">
              <div className="otp-info">
                <p>OTP has been sent to your registered email address.</p>
                <p><strong>UPI ID:</strong> {upiId}</p>
                <p><strong>Please complete the payment of ₹{transaction.amount.toLocaleString('en-IN')} to UPI ID: {transaction.upiId}</strong></p>
              </div>

              <div className="form-group">
                <label htmlFor="otpCode">Enter OTP *</label>
                <input
                  type="text"
                  id="otpCode"
                  value={otpCode}
                  onChange={(e) => setOtpCode(e.target.value)}
                  placeholder="Enter 6-digit OTP"
                  className="form-control"
                  maxLength={6}
                />
              </div>

              <div className="payment-note">
                <p><strong>Note:</strong> After completing the UPI payment, enter the OTP received in your email to confirm the transaction.</p>
              </div>
            </div>
          )}
        </div>

        <div className="modal-footer">
          {step === 'details' && (
            <>
              <button className="secondary-btn" onClick={onClose}>Cancel</button>
              <button 
                className="primary-btn" 
                onClick={handleSendOtp}
                disabled={loading || !upiId.trim()}
              >
                {loading ? 'Sending...' : 'Send OTP'}
              </button>
            </>
          )}

          {step === 'otp' && (
            <>
              <button 
                className="secondary-btn" 
                onClick={() => setStep('details')}
                disabled={loading}
              >
                Back
              </button>
              <button 
                className="primary-btn" 
                onClick={handleConfirmPayment}
                disabled={loading || !otpCode.trim()}
              >
                {loading ? 'Confirming...' : 'Confirm Payment'}
              </button>
            </>
          )}
        </div>
      </div>
    </div>
  );
};

export default PaymentModal;
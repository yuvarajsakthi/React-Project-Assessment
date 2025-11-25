export type TransactionStatus = 'Pending' | 'Completed' | 'Failed' | 'Cancelled' | 'Refunded';
export type PaymentMethod = 'UPI' | 'CreditCard' | 'DebitCard' | 'NetBanking';

export interface TransactionDto {
  transactionId: string;
  amount: number;
  transactionDate: string;
  transactionDateFormatted: string;
  status: TransactionStatus;
  paymentMethod?: PaymentMethod;
  transactionReference?: string;
  paymentOrderId?: string;
  upiId?: string;
  paymentNote?: string;
  invoiceNumber: string;
  artworkId: string;
  artworkTitle: string;
  buyerId: string;
  buyerName: string;
  sellerId: string;
  sellerName: string;
  invoicePdfBase64?: string;
  paymentDeadline?: string;
  paymentDeadlineFormatted?: string;
  isPaymentConfirmed: boolean;
  isPaymentOverdue: boolean;
}

export interface PaymentConfirmationRequest {
  transactionId: string;
  upiId: string;
  otpCode: string;
}
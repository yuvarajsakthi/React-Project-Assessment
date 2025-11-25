import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { transactionApi } from '../api';
import toast from 'react-hot-toast';
import type { TransactionDto } from '../types/transaction';

interface TransactionState {
  transactions: TransactionDto[];
  loading: boolean;
  error: string | null;
  sendPaymentOtp: (transactionId: string, buyerName: string) => Promise<boolean>;
  confirmPayment: (data: { transactionId: string; upiId: string; otpCode: string }) => Promise<boolean>;
  addTransaction: (transaction: TransactionDto) => void;
  clearError: () => void;
}

export const useTransactionStore = create<TransactionState>()(devtools((set) => ({
  transactions: [],
  loading: false,
  error: null,

  sendPaymentOtp: async (transactionId: string, buyerName: string) => {
    set({ loading: true, error: null });
    try {
      const response = await transactionApi.sendPaymentOtp(transactionId, buyerName);
      set({ loading: false });
      
      if (response.success) {
        toast.success('OTP sent to your registered email');
        return true;
      } else {
        toast.error('Failed to send OTP');
        return false;
      }
    } catch (error: any) {
      const errorMessage = error.message || 'Failed to send OTP';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      return false;
    }
  },

  confirmPayment: async (data: { transactionId: string; upiId: string; otpCode: string }) => {
    set({ loading: true, error: null });
    try {
      const response = await transactionApi.confirmPayment(data);
      set({ loading: false });
      
      if (response.success) {
        return true;
      } else {
        toast.error('Payment confirmation failed');
        return false;
      }
    } catch (error: any) {
      const errorMessage = error.message || 'Payment confirmation failed';
      set({ loading: false, error: errorMessage });
      toast.error(errorMessage);
      return false;
    }
  },

  addTransaction: (transaction: TransactionDto) => {
    set((state) => ({
      transactions: [...state.transactions, transaction]
    }));
  },

  clearError: () => set({ error: null })
}), { name: 'TransactionStore' }));
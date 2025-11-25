import api, { createFormData } from './axiosConfig';
import { API_CONFIG } from '../config/constants';
import type { ApiResponse } from '../types/artwork';
import type { TransactionDto, PaymentConfirmationRequest } from '../types/transaction';

export const transactionApi = {
  getMyPurchases: async (): Promise<ApiResponse<TransactionDto[]>> => {
    const response = await api.get(API_CONFIG.ENDPOINTS.TRANSACTION.MY_PURCHASES);
    return response.data;
  },

  getMySales: async (): Promise<ApiResponse<TransactionDto[]>> => {
    const response = await api.get(API_CONFIG.ENDPOINTS.TRANSACTION.MY_SALES);
    return response.data;
  },

  getArtworkTransaction: async (artworkId: string): Promise<ApiResponse<TransactionDto>> => {
    const response = await api.post(API_CONFIG.ENDPOINTS.TRANSACTION.GET_BY_ID, { id: artworkId });
    return response.data;
  },

  sendPaymentOtp: async (transactionId: string, email: string): Promise<ApiResponse<boolean>> => {
    const formData = createFormData({ transactionId, email });
    const response = await api.post('/transactions/send-payment-otp', formData);
    return response.data;
  },

  confirmPayment: async (request: PaymentConfirmationRequest): Promise<ApiResponse<boolean>> => {
    const formData = createFormData(request);
    const response = await api.post(API_CONFIG.ENDPOINTS.TRANSACTION.CONFIRM, formData, {
      timeout: 30000 
    });
    return response.data;
  },

  downloadReceipt: async (transactionId: string): Promise<Blob> => {
    const response = await api.post('/transactions/receipt', { id: transactionId }, {
      responseType: 'blob'
    });
    return response.data;
  },

  downloadInvoice: async (transactionId: string): Promise<Blob> => {
    const response = await api.post('/transactions/invoice', { id: transactionId }, {
      responseType: 'blob'
    });
    return response.data;
  },

  downloadArtwork: async (artworkId: string): Promise<Blob> => {
    const response = await api.post('/transactions/download-artwork', { id: artworkId }, {
      responseType: 'blob'
    });
    return response.data;
  }
};
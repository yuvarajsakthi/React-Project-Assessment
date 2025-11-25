import { onTransactionInitiated } from '../services/signalRService';
import { useTransactionStore } from '../store/transactionStore';
import toast from 'react-hot-toast';

export const useTransactionUpdates = () => {
  const { addTransaction } = useTransactionStore();

  const setupTransactionListener = () => {
    onTransactionInitiated((transaction: any) => {
      toast.success(`Payment required for ${transaction.artworkTitle || transaction.ArtworkTitle}`);
      addTransaction(transaction);
      
      window.dispatchEvent(new CustomEvent('transactionUpdated', { detail: transaction }));
    });
  };

  return { setupTransactionListener };
};
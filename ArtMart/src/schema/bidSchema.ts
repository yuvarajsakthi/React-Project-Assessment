import * as yup from 'yup';

export const bidSchema = yup.object({
  amount: yup.number().positive('Bid amount must be positive').required('Bid amount is required'),
});

export type BidFormData = yup.InferType<typeof bidSchema>;
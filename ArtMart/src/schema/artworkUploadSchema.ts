import * as yup from 'yup';

export const artworkUploadSchema = yup.object({
  title: yup.string().min(3, 'Title must be at least 3 characters').required('Title is required'),
  description: yup.string().min(10, 'Description must be at least 10 characters').required('Description is required'),
  startingPrice: yup.number().positive('Starting price must be positive').required('Starting price is required'),
  auctionStartTime: yup.string().required('Auction start time is required'),
  auctionEndTime: yup.string().required('Auction end time is required'),
  category: yup.string().required('Category is required'),
});

export type ArtworkUploadFormData = yup.InferType<typeof artworkUploadSchema>;
import * as yup from 'yup';

export const bidderRegisterSchema = yup.object({
  firstName: yup.string().required('First name is required'),
  lastName: yup.string().required('Last name is required'),
  email: yup.string().required('Email is required').email('Invalid email format'),
  password: yup.string().required('Password is required').min(6, 'Password must be at least 6 characters'),
  confirmPassword: yup.string().required('Confirm password is required')
    .oneOf([yup.ref('password')], 'Passwords must match'),
  phoneNumber: yup.string().optional(),
  otpCode: yup.string().optional(),
  agreement: yup.boolean().required().oneOf([true], 'You must agree to the terms')
});

export const artistRegisterSchema = yup.object({
  firstName: yup.string().required('First name is required'),
  lastName: yup.string().required('Last name is required'),
  galleryName: yup.string().required('Gallery name is required'),
  email: yup.string().required('Email is required').email('Invalid email format'),
  password: yup.string().required('Password is required').min(6, 'Password must be at least 6 characters'),
  confirmPassword: yup.string().required('Confirm password is required')
    .oneOf([yup.ref('password')], 'Passwords must match'),
  phoneNumber: yup.string().optional(),
  otpCode: yup.string().optional(),
  agreement: yup.boolean().required().oneOf([true], 'You must agree to the terms')
});

export type BidderRegisterFormData = yup.InferType<typeof bidderRegisterSchema>;
export type ArtistRegisterFormData = yup.InferType<typeof artistRegisterSchema>;
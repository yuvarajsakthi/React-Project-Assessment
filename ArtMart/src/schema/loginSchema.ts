import * as yup from 'yup';

export const loginSchema = yup.object({
  email: yup.string().email('Invalid email format').required('Email is required'),
  password: yup.string().min(6, 'Password must be at least 6 characters').required('Password is required'),
});

export const otpSchema = yup.object({
  otp: yup.string().length(6, 'OTP must be 6 digits').matches(/^\d+$/, 'OTP must contain only numbers').required('OTP is required'),
});

export type LoginFormData = yup.InferType<typeof loginSchema>;
export type OtpFormData = yup.InferType<typeof otpSchema>;
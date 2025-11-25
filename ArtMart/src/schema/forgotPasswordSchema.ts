import * as yup from 'yup';

export const forgotPasswordEmailSchema = yup.object({
  email: yup.string().email('Invalid email format').required('Email is required')
});

export const resetPasswordSchema = yup.object({
  newPassword: yup.string().required('Password is required').min(6, 'Password must be at least 6 characters'),
  confirmPassword: yup.string().required('Confirm password is required')
    .oneOf([yup.ref('newPassword')], 'Passwords must match')
});

export type ForgotPasswordEmailFormData = yup.InferType<typeof forgotPasswordEmailSchema>;
export type ResetPasswordFormData = yup.InferType<typeof resetPasswordSchema>;
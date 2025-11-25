import * as yup from 'yup';

export const settingsSchema = yup.object({
  firstName: yup.string().min(2, 'First name must be at least 2 characters').required('First name is required'),
  lastName: yup.string().min(1, 'Last name must be at least 1 characters').required('Last name is required'),
  phoneNumber: yup.string().optional(),
  galleryName: yup.string().optional(),
  upiId: yup.string().optional(),
});

export type SettingsFormData = yup.InferType<typeof settingsSchema>;
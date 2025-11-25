import { showToast } from './toast';
import { getApiMessage, getSuccessMessage } from './apiResponse';

export const handleApiSuccess = (response: any, defaultMessage: string = 'Operation successful') => {
  const message = getSuccessMessage(response, defaultMessage);
  showToast.success(message);
  return response;
};

export const handleApiError = (error: any, defaultMessage: string = 'Operation failed') => {
  const message = getApiMessage(error, defaultMessage);
  showToast.error(message);
  throw error;
};

export const withToast = {
  success: (apiCall: Promise<any>, successMessage?: string) => 
    apiCall.then(response => handleApiSuccess(response, successMessage)),
  
  error: (apiCall: Promise<any>, errorMessage?: string) => 
    apiCall.catch(error => handleApiError(error, errorMessage)),
    
  both: (apiCall: Promise<any>, successMessage?: string, errorMessage?: string) =>
    apiCall
      .then(response => handleApiSuccess(response, successMessage))
      .catch(error => handleApiError(error, errorMessage))
};
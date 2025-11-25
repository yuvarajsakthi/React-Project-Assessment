export const getApiMessage = (error: any, fallback: string): string => {
  return error?.response?.data?.message || 
         error?.response?.data?.errors?.[0] || 
         error?.message || 
         fallback;
};

export const getSuccessMessage = (response: any, fallback: string): string => {
  return response?.message || fallback;
};
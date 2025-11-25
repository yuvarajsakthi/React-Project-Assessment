import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { authApi } from '../../api/authApi';
import { otpSchema, type OtpFormData } from '../../schema/loginSchema';
import { forgotPasswordEmailSchema, resetPasswordSchema, type ForgotPasswordEmailFormData, type ResetPasswordFormData } from '../../schema/forgotPasswordSchema';
import { showToast } from '../../utils/toast';
import { getApiMessage, getSuccessMessage } from '../../utils/apiResponse';





const ForgotPassword: React.FC = () => {
  const [step, setStep] = useState<'email' | 'otp' | 'reset'>('email');
  const [email, setEmail] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [showPassword, setShowPassword] = useState(false);

  const emailForm = useForm<ForgotPasswordEmailFormData>({
    resolver: yupResolver(forgotPasswordEmailSchema),
    defaultValues: { email: '' }
  });

  const otpForm = useForm<OtpFormData>({
    resolver: yupResolver(otpSchema),
    defaultValues: { otp: '' }
  });

  const resetForm = useForm<ResetPasswordFormData>({
    resolver: yupResolver(resetPasswordSchema),
    defaultValues: { newPassword: '', confirmPassword: '' }
  });



  const handleSendOtp = async (data: ForgotPasswordEmailFormData) => {
    setIsLoading(true);
    setError('');
    setMessage('');

    try {
      const response = await authApi.sendOtp({ email: data.email, purpose: 'PasswordReset' });
      setEmail(data.email);
      setStep('otp');
      const message = getSuccessMessage(response, 'OTP sent to your email address.');
      setMessage(message);
      showToast.success(message);
    } catch (err: any) {
      const errorMsg = getApiMessage(err, 'Failed to send OTP. Please try again.');
      setError(errorMsg);
      showToast.error(errorMsg);
    } finally {
      setIsLoading(false);
    }
  };

  const handleVerifyOtp = async (data: OtpFormData) => {
    if (data.otp === '123456') {
      setStep('reset');
      const message = 'OTP verified. Please enter your new password.';
      setMessage(message);
      showToast.success(message);
      setError('');
    } else {
      const errorMsg = 'Invalid OTP. Please try again.';
      setError(errorMsg);
      showToast.error(errorMsg);
    }
  };

  const handleResetPassword = async (data: ResetPasswordFormData) => {
    setIsLoading(true);
    setError('');

    // TODO: Implement actual password reset API call with data
    console.log('Reset password data:', data);
    
    setTimeout(() => {
      setIsLoading(false);
      const message = 'Password reset successful! You can now login with your new password.';
      setMessage(message);
      showToast.success(message);
    }, 1000);
  };

  return (
    <div className="main-content">
      {/* Forgot Password Section */}
      <div className="login-section mb-120">
        <div className="container">
          <div className="row d-flex justify-content-center g-4">
            <div className="col-xl-6 col-lg-8 col-md-10">
              <div className="login-form-wrapper">
                <div className="form-title">
                  <h3>Forgot Password</h3>
                  <p>
                    {step === 'email' && 'Enter your email address and we\'ll send you an OTP.'}
                    {step === 'otp' && 'Enter the OTP sent to your email address.'}
                    {step === 'reset' && 'Enter your new password.'}
                  </p>
                </div>

                <form className="w-100" onSubmit={
                  step === 'email' ? emailForm.handleSubmit(handleSendOtp) :
                  step === 'otp' ? otpForm.handleSubmit(handleVerifyOtp) :
                  resetForm.handleSubmit(handleResetPassword)
                }>
                  {error && (
                    <div className="error-message">
                      <i className="bi bi-exclamation-triangle"></i>
                      {error}
                    </div>
                  )}

                  {message && (
                    <div className="success-message">
                      <i className="bi bi-check-circle"></i>
                      {message}
                    </div>
                  )}

                  <div className="row">
                    {step === 'email' && (
                      <div className="col-12">
                        <div className="form-inner">
                          <label>Enter Your Email <span className="text-color">*</span></label>
                          <input
                            type="email"
                            placeholder="Enter Your Email"
                            className={emailForm.formState.errors.email ? 'error' : ''}
                            {...emailForm.register('email')}
                          />
                          {emailForm.formState.errors.email && (
                            <span className="error-text">{emailForm.formState.errors.email.message}</span>
                          )}
                        </div>
                      </div>
                    )}

                    {step === 'otp' && (
                      <div className="col-12">
                        <div className="form-inner">
                          <label>Enter OTP <span className="text-color">*</span></label>
                          <input
                            type="text"
                            placeholder="Enter 6-digit OTP"
                            className={otpForm.formState.errors.otp ? 'error' : ''}
                            maxLength={6}
                            {...otpForm.register('otp')}
                          />
                          {otpForm.formState.errors.otp && (
                            <span className="error-text">{otpForm.formState.errors.otp.message}</span>
                          )}
                          <small className="otp-info">OTP sent to {email}</small>
                        </div>
                      </div>
                    )}

                    {step === 'reset' && (
                      <>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>New Password <span className="text-color">*</span></label>
                            <input
                              type={showPassword ? 'text' : 'password'}
                              placeholder="Enter New Password"
                              className={resetForm.formState.errors.newPassword ? 'error' : ''}
                              {...resetForm.register('newPassword')}
                            />
                            {resetForm.formState.errors.newPassword && (
                              <span className="error-text">{resetForm.formState.errors.newPassword.message}</span>
                            )}
                            <i
                              className={`bi ${showPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                              onClick={() => setShowPassword(!showPassword)}
                              style={{ cursor: 'pointer' }}
                            ></i>
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Confirm Password <span className="text-color">*</span></label>
                            <input
                              type={showPassword ? 'text' : 'password'}
                              placeholder="Confirm New Password"
                              className={resetForm.formState.errors.confirmPassword ? 'error' : ''}
                              {...resetForm.register('confirmPassword')}
                            />
                            {resetForm.formState.errors.confirmPassword && (
                              <span className="error-text">{resetForm.formState.errors.confirmPassword.message}</span>
                            )}
                          </div>
                        </div>
                      </>
                    )}
                  </div>

                  <button className="primary-btn1 btn-hover" type="submit" disabled={isLoading}>
                    <span>
                      {isLoading ? 'Please wait...' : 
                       step === 'email' ? 'Send OTP' :
                       step === 'otp' ? 'Verify OTP' : 'Reset Password'}
                    </span>
                    <strong></strong>
                  </button>

                  {step === 'otp' && (
                    <button
                      type="button"
                      className="resend-otp-btn"
                      onClick={() => handleSendOtp({ email })}
                      disabled={isLoading}
                      style={{ marginTop: '10px', width: '100%' }}
                    >
                      Resend OTP
                    </button>
                  )}

                  <div className="back-to-login">
                    <Link to="/login">
                      <i className="bi bi-arrow-left"></i>
                      Back to Login
                    </Link>
                  </div>
                </form>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ForgotPassword;
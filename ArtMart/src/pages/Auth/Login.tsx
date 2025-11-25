import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import '../../assets/styles/login.css';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { useAuthStore } from '../../store/authStore';
import { loginSchema, otpSchema, type LoginFormData, type OtpFormData } from '../../schema/loginSchema';
import { APP_ROUTES } from '../../config/constants';
import { showToast } from '../../utils/toast';
import { getApiMessage } from '../../utils/apiResponse';
type LoginMethod = 'password' | 'otp';

const Login = () => {
  const navigate = useNavigate();
  const { login, loginWithOtp, sendOtp, loading, error, clearError } = useAuthStore();
  
  const [loginMethod, setLoginMethod] = useState<LoginMethod>('password');
  const [showPassword, setShowPassword] = useState(false);
  const [otpSent, setOtpSent] = useState(false);
  const [email, setEmail] = useState('');
  const [rememberMe, setRememberMe] = useState(false);
  const [otpLoading, setOtpLoading] = useState(false);
  const [formKey, setFormKey] = useState(0);

  // Reset forms when switching methods
  const handleMethodChange = (method: LoginMethod) => {
    setLoginMethod(method);
    setOtpSent(false);
    setEmail('');
    clearError();
    setFormKey(prev => prev + 1); // Force form remount
  };

  const loginForm = useForm<LoginFormData>({
    resolver: yupResolver(loginSchema),
    defaultValues: { email: '', password: '' },
    mode: 'onChange'
  });

  const otpForm = useForm<OtpFormData>({
    resolver: yupResolver(otpSchema),
    defaultValues: { otp: '' },
    mode: 'onChange'
  });

  const handleSendOtp = async (e?: React.MouseEvent) => {
    e?.preventDefault();
    if (!email) return;
    
    setOtpLoading(true);
    try {
      await sendOtp({ email, purpose: 'Login' });
      setOtpSent(true);
      showToast.success('OTP sent successfully!');
    } catch (err: any) {
      const message = getApiMessage(err, error || 'Failed to send OTP');
      showToast.error(message);
    } finally {
      setOtpLoading(false);
    }
  };

  const handlePasswordLogin = async (data: LoginFormData) => {
    try {
      await login({
        email: data.email,
        password: data.password,
        rememberMe
      });
      showToast.success('Login successful!');
      
      // Get the updated user from store after login
      const { user } = useAuthStore.getState();
      if (user?.isArtist) {
        navigate('/artist-dashboard');
      } else if (user?.isBidder) {
        navigate('/bidder-dashboard');
      } else {
        navigate(APP_ROUTES.DASHBOARD);
      }
    } catch (err: any) {
      const message = getApiMessage(err, error || 'Login failed. Please check your credentials.');
      showToast.error(message);
    }
  };

  const handleOtpLogin = async (data: OtpFormData) => {
    try {
      await loginWithOtp({ email, otpCode: data.otp });
      showToast.success('Login successful!');
      
      // Get the updated user from store after login
      const { user } = useAuthStore.getState();
      if (user?.isArtist) {
        navigate('/artist-dashboard');
      } else if (user?.isBidder) {
        navigate('/bidder-dashboard');
      } else {
        navigate(APP_ROUTES.DASHBOARD);
      }
    } catch (err: any) {
      const message = getApiMessage(err, error || 'Invalid OTP. Please try again.');
      showToast.error(message);
    }
  };

  return (
    <div className="main-content">
      {/* Login Section */}
      <div className="login-section mb-120">
        <div className="container">
          <div className="row d-flex justify-content-center g-4">
            <div className="col-xl-6 col-lg-8 col-md-10">
              <div className="login-form-wrapper">
                <div className="form-title">
                  <h3>Log In</h3>
                  <p>New Member? <Link to={APP_ROUTES.REGISTER}>signup here</Link></p>
                </div>

                <div className="login-method-toggle">
                  <button
                    type="button"
                    className={`method-btn ${loginMethod === 'password' ? 'active' : ''}`}
                    onClick={() => handleMethodChange('password')}
                  >
                    Password Login
                  </button>
                  <button
                    type="button"
                    className={`method-btn ${loginMethod === 'otp' ? 'active' : ''}`}
                    onClick={() => handleMethodChange('otp')}
                  >
                    OTP Login
                  </button>
                </div>

                {error && (
                  <div className="error-message">
                    <i className="bi bi-exclamation-triangle"></i>
                    {typeof error === 'string' ? error : 'An error occurred during login'}
                  </div>
                )}

                <form key={formKey} className="w-100" onSubmit={(e) => e.preventDefault()}>
                  {loginMethod === 'password' ? (
                    <div className="row">
                      <div className="col-12">
                        <div className="form-inner">
                          <label>Enter Your Email <span className="text-color">*</span></label>
                          <input
                            type="email"
                            placeholder="Enter Your Email"
                            {...loginForm.register('email')}
                          />
                          {loginForm.formState.errors.email && (
                            <span className="error-text">{loginForm.formState.errors.email.message}</span>
                          )}
                        </div>
                      </div>
                      <div className="col-12">
                        <div className="form-inner">
                          <label>Password <span className="text-color">*</span></label>
                          <input
                            type={showPassword ? 'text' : 'password'}
                            placeholder="Password"
                            {...loginForm.register('password')}
                          />
                          <i
                            className={`bi ${showPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                            onClick={() => setShowPassword(!showPassword)}
                            style={{ cursor: 'pointer' }}
                          />
                          {loginForm.formState.errors.password && (
                            <span className="error-text">{loginForm.formState.errors.password.message}</span>
                          )}
                        </div>
                      </div>
                      <div className="col-12">
                        <div className="form-agreement form-inner d-flex justify-content-between flex-wrap">
                          <div className="form-inner2">
                            <label htmlFor="remember_me" className="containerss">
                              <input 
                                type="checkbox" 
                                id="remember_me" 
                                name="remember" 
                                checked={rememberMe}
                                onChange={(e) => setRememberMe(e.target.checked)}
                              />
                              <span className="checkmark"></span>
                              <span className="text">Remember me</span>
                            </label>
                          </div>
                          <Link to="/forgot-password" className="forgot-pass">Forgotten Password</Link>
                        </div>
                      </div>
                    </div>
                  ) : (
                    <div className="row">
                      {!otpSent ? (
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Enter Your Email <span className="text-color">*</span></label>
                            <input
                              type="email"
                              placeholder="Enter Your Email"
                              value={email}
                              onChange={(e) => setEmail(e.target.value)}
                              required
                            />
                          </div>
                        </div>
                      ) : (
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Enter OTP <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="Enter 6-digit OTP"
                              maxLength={6}
                              {...otpForm.register('otp')}
                            />
                            <small className="otp-info">OTP sent to {email}</small>
                            {otpForm.formState.errors.otp && (
                              <span className="error-text">{otpForm.formState.errors.otp.message}</span>
                            )}
                          </div>
                        </div>
                      )}
                    </div>
                  )}

                  <button 
                    className={`primary-btn1 btn-hover ${(loading || otpLoading) ? 'loading' : ''}`}
                    type="button"
                    onClick={(e) => {
                      e.preventDefault();
                      if (loginMethod === 'password') {
                        loginForm.handleSubmit(handlePasswordLogin)();
                      } else if (loginMethod === 'otp' && !otpSent) {
                        handleSendOtp(e);
                      } else {
                        otpForm.handleSubmit(handleOtpLogin)();
                      }
                    }}
                    disabled={loading || otpLoading}
                  >
                    <span className="btn-text">
                      {loading ? 'Logging in...' : 
                       otpLoading ? 'Sending OTP...' :
                       loginMethod === 'password' ? 'Log In' :
                       !otpSent ? 'Send OTP' : 'Log In'}
                    </span>
                    {(loading || otpLoading) && <span className="btn-spinner"></span>}
                  </button>

                  {loginMethod === 'otp' && otpSent && (
                    <div className="d-flex justify-content-between mt-3">
                      <button type="button" className="resend-otp-btn" onClick={handleSendOtp} disabled={loading}>
                        Resend OTP
                      </button>
                      <button
                        type="button"
                        className="change-method-btn"
                        onClick={() => {
                          setLoginMethod('password');
                          setOtpSent(false);
                          clearError();
                        }}
                      >
                        Use Password Instead
                      </button>
                    </div>
                  )}


                </form>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Login;
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import '../../assets/styles/login.css';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { useAuthStore } from '../../store/authStore';
import { authApi } from '../../api/authApi';
import { bidderRegisterSchema, artistRegisterSchema, type BidderRegisterFormData, type ArtistRegisterFormData } from '../../schema/registerSchema';
import { APP_ROUTES } from '../../config/constants';
import { showToast } from '../../utils/toast';
import { getApiMessage, getSuccessMessage } from '../../utils/apiResponse';
const Register = () => {
  const navigate = useNavigate();
  const { loading, error, clearError, sendOtp } = useAuthStore();
  const [activeTab, setActiveTab] = useState<'User' | 'Art Gallery'>('User');
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [otpSent, setOtpSent] = useState(false);
  const [otpLoading, setOtpLoading] = useState(false);
  const [registrationData, setRegistrationData] = useState<any>(null);

  const bidderForm = useForm<BidderRegisterFormData>({
    resolver: yupResolver(bidderRegisterSchema),
    context: { otpSent },
    defaultValues: {
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      confirmPassword: '',
      phoneNumber: '',
      otpCode: '',
      agreement: false
    }
  });

  const artistForm = useForm<ArtistRegisterFormData>({
    resolver: yupResolver(artistRegisterSchema),
    context: { otpSent },
    defaultValues: {
      firstName: '',
      lastName: '',
      galleryName: '',
      email: '',
      password: '',
      confirmPassword: '',
      phoneNumber: '',
      otpCode: '',
      agreement: false
    }
  });

  const handleTabChange = (tab: 'User' | 'Art Gallery') => {
    setActiveTab(tab);
    setOtpSent(false);
    setRegistrationData(null);
    clearError();
  };

  const handleSendOtp = async (email: string) => {
    setOtpLoading(true);
    try {
      await sendOtp({ email, purpose: 'Registration' });
      setOtpSent(true);
      showToast.success('OTP sent successfully!');
    } catch (err: any) {
      showToast.error(getApiMessage(err, 'Failed to send OTP'));
    } finally {
      setOtpLoading(false);
    }
  };

  const onBidderSubmit = async (data: BidderRegisterFormData) => {
    if (!otpSent) {
      setRegistrationData(data);
      await handleSendOtp(data.email);
      return;
    }

    try {
      const registerData = {
        firstName: data.firstName,
        lastName: data.lastName,
        email: registrationData?.email || data.email,
        password: registrationData?.password || data.password,
        confirmPassword: registrationData?.confirmPassword || data.confirmPassword,
        phoneNumber: registrationData?.phoneNumber || data.phoneNumber || '',
        otpCode: data.otpCode || ''
      };
      
      const response = await authApi.registerBidder(registerData);
      showToast.success(getSuccessMessage(response, 'Account created successfully!'));
      navigate(APP_ROUTES.LOGIN);
    } catch (err: any) {
      showToast.error(getApiMessage(err, 'Registration failed. Please try again.'));
    }
  };

  const onArtistSubmit = async (data: ArtistRegisterFormData) => {
    if (!otpSent) {
      setRegistrationData(data);
      await handleSendOtp(data.email);
      return;
    }

    try {
      const registerData = {
        firstName: data.firstName,
        lastName: data.lastName,
        galleryName: registrationData?.galleryName || data.galleryName,
        email: registrationData?.email || data.email,
        password: registrationData?.password || data.password,
        confirmPassword: registrationData?.confirmPassword || data.confirmPassword,
        phoneNumber: registrationData?.phoneNumber || data.phoneNumber || '',
        otpCode: data.otpCode || ''
      };
      
      const response = await authApi.registerArtist(registerData);
      showToast.success(getSuccessMessage(response, 'Gallery account created successfully!'));
      navigate(APP_ROUTES.LOGIN);
    } catch (err: any) {
      showToast.error(getApiMessage(err, 'Registration failed. Please try again.'));
    }
  };

  return (
    <div className="main-content">
      {/* Register Section */}
      <div className="login-section mb-120">
        <div className="container">
          <div className="row d-flex justify-content-center g-4">
            <div className="col-xl-6 col-lg-8 col-md-10">
              <div className="login-form-wrapper">
                <div className="form-title">
                  <h3>Sign Up</h3>
                  <p>Do you already have an account? <Link to={APP_ROUTES.LOGIN}>Log in here</Link></p>
                </div>
                
                <ul className="nav nav-tabs" id="myTab" role="tablist">
                  <li className="nav-item" role="presentation">
                    <button 
                      className={`nav-link ${activeTab === 'User' ? 'active' : ''}`} 
                      onClick={() => handleTabChange('User')}
                      type="button"
                    >
                      User
                    </button>
                  </li>
                  <li className="nav-item" role="presentation">
                    <button 
                      className={`nav-link ${activeTab === 'Art Gallery' ? 'active' : ''}`} 
                      onClick={() => handleTabChange('Art Gallery')}
                      type="button"
                    >
                      Art Gallery
                    </button>
                  </li>
                </ul>

                {error && (
                  <div className="error-message">
                    <i className="bi bi-exclamation-triangle"></i>
                    {error}
                  </div>
                )}

                <div className="tab-content" id="myTabContent">

                  {/* User Registration Tab */}
                  <div className={`tab-pane fade ${activeTab === 'User' ? 'show active' : ''}`}>
                    <form className="w-100" onSubmit={bidderForm.handleSubmit(onBidderSubmit)}>
                      <div className="row">
                        <div className="col-md-6">
                          <div className="form-inner">
                            <label>First Name <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="First Name"
                              {...bidderForm.register('firstName')}
                            />
                            {bidderForm.formState.errors.firstName && (
                              <span className="error-text">{bidderForm.formState.errors.firstName.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-md-6">
                          <div className="form-inner">
                            <label>Last Name <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="Last Name"
                              {...bidderForm.register('lastName')}
                            />
                            {bidderForm.formState.errors.lastName && (
                              <span className="error-text">{bidderForm.formState.errors.lastName.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Enter Your Email <span className="text-color">*</span></label>
                            <input
                              type="email"
                              placeholder="Enter Your Email"
                              {...bidderForm.register('email')}
                            />
                            {bidderForm.formState.errors.email && (
                              <span className="error-text">{bidderForm.formState.errors.email.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Phone Number</label>
                            <input
                              type="tel"
                              placeholder="Enter Your Phone Number"
                              {...bidderForm.register('phoneNumber')}
                            />
                            {bidderForm.formState.errors.phoneNumber && (
                              <span className="error-text">{bidderForm.formState.errors.phoneNumber.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Create Password <span className="text-color">*</span></label>
                            <input
                              type={showPassword ? 'text' : 'password'}
                              placeholder="Create Password"
                              {...bidderForm.register('password')}
                            />
                            <i
                              className={`bi ${showPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                              onClick={() => setShowPassword(!showPassword)}
                              id="togglePassword"
                            />
                            {bidderForm.formState.errors.password && (
                              <span className="error-text">{bidderForm.formState.errors.password.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Confirm Password <span className="text-color">*</span></label>
                            <input
                              type={showConfirmPassword ? 'text' : 'password'}
                              placeholder="Confirm Password"
                              {...bidderForm.register('confirmPassword')}
                            />
                            <i
                              className={`bi ${showConfirmPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
                              id="togglePassword2"
                            />
                            {bidderForm.formState.errors.confirmPassword && (
                              <span className="error-text">{bidderForm.formState.errors.confirmPassword.message}</span>
                            )}
                          </div>
                        </div>
                        {otpSent && (
                          <div className="col-12">
                            <div className="form-inner">
                              <label>Enter OTP <span className="text-color">*</span></label>
                              <input
                                type="text"
                                placeholder="Enter 6-digit OTP"
                                maxLength={6}
                                {...bidderForm.register('otpCode')}
                              />
                              <small className="otp-info">OTP sent to {registrationData?.email}</small>
                              {bidderForm.formState.errors.otpCode && (
                                <span className="error-text">{bidderForm.formState.errors.otpCode.message}</span>
                              )}
                            </div>
                          </div>
                        )}
                        <div className="col-12">
                          <div className="form-agreement form-inner d-flex justify-content-between flex-wrap">
                            <div className="form-inner2">
                              <label className="containerss">
                                <input type="checkbox" {...bidderForm.register('agreement')} />
                                <span className="checkmark"></span>
                                <span className="text">I agree to the <Link to="/terms-conditions">Terms & Policy</Link></span>
                              </label>
                              {bidderForm.formState.errors.agreement && (
                                <span className="error-text">{bidderForm.formState.errors.agreement.message}</span>
                              )}
                            </div>
                          </div>
                        </div>
                      </div>
                      <button className="primary-btn1 btn-hover" type="submit" disabled={loading || otpLoading}>
                        <span>
                          {loading ? 'Creating Account...' : 
                           otpLoading ? 'Sending OTP...' :
                           !otpSent ? 'Send OTP' : 'Create Account'}
                        </span>
                        <strong></strong>
                      </button>
                    </form>
                  </div>

                  {/* Art Gallery Registration Tab */}
                  <div className={`tab-pane fade ${activeTab === 'Art Gallery' ? 'show active' : ''}`}>
                    <form className="w-100" onSubmit={artistForm.handleSubmit(onArtistSubmit)}>
                      <div className="row">
                        <div className="col-md-6">
                          <div className="form-inner">
                            <label>First Name <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="First Name"
                              {...artistForm.register('firstName')}
                            />
                            {artistForm.formState.errors.firstName && (
                              <span className="error-text">{artistForm.formState.errors.firstName.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-md-6">
                          <div className="form-inner">
                            <label>Last Name <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="Last Name"
                              {...artistForm.register('lastName')}
                            />
                            {artistForm.formState.errors.lastName && (
                              <span className="error-text">{artistForm.formState.errors.lastName.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Gallery Name <span className="text-color">*</span></label>
                            <input
                              type="text"
                              placeholder="Gallery Name"
                              {...artistForm.register('galleryName')}
                            />
                            {artistForm.formState.errors.galleryName && (
                              <span className="error-text">{artistForm.formState.errors.galleryName.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Enter Your Email <span className="text-color">*</span></label>
                            <input
                              type="email"
                              placeholder="Enter Your Email"
                              {...artistForm.register('email')}
                            />
                            {artistForm.formState.errors.email && (
                              <span className="error-text">{artistForm.formState.errors.email.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Phone Number</label>
                            <input
                              type="tel"
                              placeholder="Enter Your Phone Number"
                              {...artistForm.register('phoneNumber')}
                            />
                            {artistForm.formState.errors.phoneNumber && (
                              <span className="error-text">{artistForm.formState.errors.phoneNumber.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Create Password <span className="text-color">*</span></label>
                            <input
                              type={showPassword ? 'text' : 'password'}
                              placeholder="Create Password"
                              {...artistForm.register('password')}
                            />
                            <i
                              className={`bi ${showPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                              onClick={() => setShowPassword(!showPassword)}
                              id="togglePassword3"
                            />
                            {artistForm.formState.errors.password && (
                              <span className="error-text">{artistForm.formState.errors.password.message}</span>
                            )}
                          </div>
                        </div>
                        <div className="col-12">
                          <div className="form-inner">
                            <label>Confirm Password <span className="text-color">*</span></label>
                            <input
                              type={showConfirmPassword ? 'text' : 'password'}
                              placeholder="Confirm Password"
                              {...artistForm.register('confirmPassword')}
                            />
                            <i
                              className={`bi ${showConfirmPassword ? 'bi-eye' : 'bi-eye-slash'}`}
                              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
                              id="togglePassword4"
                            />
                            {artistForm.formState.errors.confirmPassword && (
                              <span className="error-text">{artistForm.formState.errors.confirmPassword.message}</span>
                            )}
                          </div>
                        </div>
                        {otpSent && (
                          <div className="col-12">
                            <div className="form-inner">
                              <label>Enter OTP <span className="text-color">*</span></label>
                              <input
                                type="text"
                                placeholder="Enter 6-digit OTP"
                                maxLength={6}
                                {...artistForm.register('otpCode')}
                              />
                              <small className="otp-info">OTP sent to {registrationData?.email}</small>
                              {artistForm.formState.errors.otpCode && (
                                <span className="error-text">{artistForm.formState.errors.otpCode.message}</span>
                              )}
                            </div>
                          </div>
                        )}
                        <div className="col-12">
                          <div className="form-agreement form-inner d-flex justify-content-between flex-wrap">
                            <div className="form-inner2">
                              <label className="containerss">
                                <input type="checkbox" {...artistForm.register('agreement')} />
                                <span className="checkmark"></span>
                                <span className="text">I agree to the <Link to="/terms-conditions">Terms & Policy</Link></span>
                              </label>
                              {artistForm.formState.errors.agreement && (
                                <span className="error-text">{artistForm.formState.errors.agreement.message}</span>
                              )}
                            </div>
                          </div>
                        </div>
                      </div>
                      <button className="primary-btn1 btn-hover" type="submit" disabled={loading || otpLoading}>
                        <span>
                          {loading ? 'Creating Account...' : 
                           otpLoading ? 'Sending OTP...' :
                           !otpSent ? 'Send OTP' : 'Create Account'}
                        </span>
                        <strong></strong>
                      </button>
                    </form>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Register;
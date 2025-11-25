import { useState, useEffect } from 'react';
import { useAuthStore } from '../../store/authStore';
import { useUserStore } from '../../store/userStore';
import { settingsSchema } from '../../schema/settingsSchema';
import { showToast } from '../../utils/toast';
const Settings = () => {
  const { user, setUser } = useAuthStore();
  const { loading, updateArtistProfile, updateBidderProfile } = useUserStore();
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    galleryName: '',
    upiId: ''
  });
  const [profileImage, setProfileImage] = useState<File | null>(null);
  const [currentImageUrl, setCurrentImageUrl] = useState<string>('');
  const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});

  const validateForm = async () => {
    try {
      await settingsSchema.validate(formData, { abortEarly: false });
      setValidationErrors({});
      return true;
    } catch (error: any) {
      const errors: Record<string, string> = {};
      error.inner?.forEach((err: any) => {
        if (err.path) errors[err.path] = err.message;
      });
      setValidationErrors(errors);
      return false;
    }
  };

  useEffect(() => {
    if (user) {
      setFormData({
        firstName: user.firstName || '',
        lastName: user.lastName || '',
        email: user.email || '',
        phoneNumber: user.phoneNumber || '',
        galleryName: user.galleryName || '',
        upiId: user.upiId || ''
      });
      setCurrentImageUrl(user.profileImage || '');
    }
  }, [user]);

  const handleProfileUpdate = async (e: React.FormEvent) => {
    e.preventDefault();

    // Validate form
    const isValid = await validateForm();
    if (!isValid) {
      showToast.error('Please fix the validation errors');
      return;
    }

    try {
      const updateData = {
        firstName: formData.firstName,
        lastName: formData.lastName,
        phoneNumber: formData.phoneNumber,
        upiId: formData.upiId,
        ...(user?.isArtist && { galleryName: formData.galleryName }),
        ...(profileImage && { profileImage })
      };

      const response = user?.isArtist 
        ? await updateArtistProfile(updateData)
        : await updateBidderProfile(updateData);

      if (response.success) {
        // Update user data and refresh profile image
        const updatedUser = { ...user!, ...formData };
        if (response.data?.profileImage) {
          updatedUser.profileImage = response.data.profileImage;
          setCurrentImageUrl(response.data.profileImage);
        }
        setUser(updatedUser);
        setProfileImage(null); // Clear selected file
      }
    } catch (error) {
      // Error handling is done in the store
    }
  };

  const handleImageChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setProfileImage(file);
      // Show preview of selected image
      const reader = new FileReader();
      reader.onload = (event) => {
        setCurrentImageUrl(event.target?.result as string);
      };
      reader.readAsDataURL(file);
    }
  };

  return (
    <div className="main-content">
      {/* Settings Section */}
      <div className="settings-section mb-5">
        <div className="container">
          <div className="row justify-content-center">
            <div className="col-lg-8">
              <div className="card shadow-sm">
                <div className="card-header">
                  <h5 className="mb-0">Profile Settings</h5>
                </div>
                <div className="card-body">
                  <form onSubmit={handleProfileUpdate}>
                    {currentImageUrl && (
                      <div className="mb-3 text-center">
                        <img 
                          src={currentImageUrl} 
                          alt="Profile" 
                          className="rounded-circle"
                          style={{ width: '80px', height: '80px', objectFit: 'cover' }}
                        />
                      </div>
                    )}
                    <div className="row">
                      <div className="col-md-6">
                        <div className="mb-3">
                          <label className="form-label">First Name</label>
                          <input
                            type="text"
                            className="form-control"
                            value={formData.firstName}
                            onChange={(e) => {
                              setFormData({...formData, firstName: e.target.value});
                              if (validationErrors.firstName) {
                                setValidationErrors(prev => ({...prev, firstName: ''}));
                              }
                            }}
                            required
                          />
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="mb-3">
                          <label className="form-label">Last Name</label>
                          <input
                            type="text"
                            className="form-control"
                            value={formData.lastName}
                            onChange={(e) => {
                              setFormData({...formData, lastName: e.target.value});
                              if (validationErrors.lastName) {
                                setValidationErrors(prev => ({...prev, lastName: ''}));
                              }
                            }}
                            required
                          />
                          {validationErrors.lastName && (
                            <small className="text-danger">{validationErrors.lastName}</small>
                          )}
                        </div>
                      </div>
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Email</label>
                      <input
                        type="email"
                        className="form-control"
                        value={formData.email}
                        onChange={(e) => setFormData({...formData, email: e.target.value})}
                        required
                        disabled
                      />
                      <small className="form-text text-muted">Email cannot be changed</small>
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Phone Number</label>
                      <input
                        type="tel"
                        className="form-control"
                        value={formData.phoneNumber}
                        onChange={(e) => setFormData({...formData, phoneNumber: e.target.value})}
                      />
                    </div>
                    {user?.isArtist && (
                      <div className="mb-3">
                        <label className="form-label">Gallery Name</label>
                        <input
                          type="text"
                          className="form-control"
                          value={formData.galleryName}
                          onChange={(e) => setFormData({...formData, galleryName: e.target.value})}
                        />
                      </div>
                    )}
                    <div className="mb-3">
                      <label className="form-label">UPI ID</label>
                      <input
                        type="text"
                        className="form-control"
                        value={formData.upiId}
                        onChange={(e) => setFormData({...formData, upiId: e.target.value})}
                        placeholder="user@paytm"
                      />
                      <small className="form-text text-muted">
                        Used for payments and transactions
                      </small>
                    </div>
                    <div className="mb-3">
                      <label className="form-label">Update Profile Image</label>
                      <input
                        type="file"
                        className="form-control"
                        accept="image/*"
                        onChange={handleImageChange}
                      />
                      <small className="form-text text-muted">Choose a new image to update your profile picture</small>
                    </div>
                    <button type="submit" className="btn btn-primary" disabled={loading}>
                      {loading ? 'Updating...' : 'Update Profile'}
                    </button>
                  </form>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Settings;
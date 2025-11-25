import React, { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useArtworkStore } from '../../store/artworkStore';
import { artworkApi } from '../../api/artworkApi';
import { artworkUploadSchema } from '../../schema/artworkUploadSchema';
import { showToast } from '../../utils/toast';
import { getApiMessage, getSuccessMessage } from '../../utils/apiResponse';
const UploadArtwork: React.FC = () => {
  const navigate = useNavigate();
  const { uploadArtwork, loading } = useArtworkStore();
  const [images, setImages] = useState<File[]>([]);
  const [categories, setCategories] = useState<string[]>([]);
  const [loadingCategories, setLoadingCategories] = useState(true);
  const [categoryError, setCategoryError] = useState(false);
  const [submitError, setSubmitError] = useState<string | null>(null);

  const [formData, setFormData] = useState({
    title: '',
    description: '',
    category: '',
    startingPrice: '',
    auctionStartTime: '',
    auctionEndTime: ''
  });
  const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});

  const validateForm = async () => {
    try {
      await artworkUploadSchema.validate({
        ...formData,
        startingPrice: parseFloat(formData.startingPrice) || 0
      }, { abortEarly: false });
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

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
    // Clear validation error when user starts typing
    if (validationErrors[name]) {
      setValidationErrors(prev => ({ ...prev, [name]: '' }));
    }
  };

  // Fallback categories if API fails
  const fallbackCategories = ['Painting', 'Sculpture', 'Photography', 'DigitalArt', 'Drawing', 'PrintMaking', 'MixedMedia', 'Ceramics', 'Textile', 'Abstract'];

  useEffect(() => {
    const fetchCategories = async () => {
      try {
        const response = await artworkApi.getCategories();
        if (response.success && response.data) {
          setCategories(response.data);
        } else {
          throw new Error('Invalid response');
        }
      } catch (error) {
        console.error('Failed to fetch categories:', error);
        setCategoryError(true);
        setCategories(fallbackCategories);
      } finally {
        setLoadingCategories(false);
      }
    };
    fetchCategories();
  }, []);



  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files) {
      setImages(Array.from(e.target.files));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitError(null);
    
    // Validate form
    const isValid = await validateForm();
    if (!isValid) {
      setSubmitError('Please fix the validation errors');
      return;
    }
    
    // Validation for images
    if (images.length === 0) {
      setSubmitError('Please select at least one image');
      return;
    }
    
    // Check auction times
    if (new Date(formData.auctionStartTime) >= new Date(formData.auctionEndTime)) {
      setSubmitError('Auction end time must be after start time');
      return;
    }
    
    try {
      const artworkData = {
        title: formData.title,
        description: formData.description,
        category: formData.category as any,
        startingPrice: parseFloat(formData.startingPrice),
        auctionStartTime: formData.auctionStartTime,
        auctionEndTime: formData.auctionEndTime
      };
      const response = await uploadArtwork(artworkData, images);
      showToast.success(getSuccessMessage(response, 'Artwork uploaded successfully!'));
      navigate('/my-artworks');
    } catch (error: any) {
      const message = getApiMessage(error, 'Failed to upload artwork. Please try again.');
      setSubmitError(message);
      showToast.error(message);
    }
  };

  return (
    <div className="main-content">
      <div className="upload-artwork-section mb-120">
        <div className="container">
          <div className="row justify-content-center">
            <div className="col-lg-8">
              <div className="upload-form-card">
                <div className="section-title text-center">
                  <h2>Upload New Artwork</h2>
                  <p>Share your creativity with art collectors worldwide</p>
                </div>

                <form onSubmit={handleSubmit} className="artwork-form">
                  <div className="row">
                    <div className="col-md-6">
                      <div className="form-group">
                        <label>Artwork Title *</label>
                        <input
                          type="text"
                          name="title"
                          className="form-control"
                          value={formData.title}
                          onChange={handleInputChange}
                          required
                        />
                        {validationErrors.title && (
                          <small className="text-danger">{validationErrors.title}</small>
                        )}
                      </div>
                    </div>
                    <div className="col-md-6">
                      <div className="form-group">
                        <label>Category *</label>
                        <select
                          name="category"
                          className="form-control"
                          value={formData.category}
                          onChange={handleInputChange}
                          required
                          disabled={loadingCategories}
                        >
                          <option value="">
                            {loadingCategories ? 'Loading categories...' : 'Select Category'}
                          </option>
                          {categories.map(category => (
                            <option key={category} value={category}>
                              {category.replace(/([A-Z])/g, ' $1').trim()}
                            </option>
                          ))}
                        </select>
                        {categoryError && (
                          <small className="text-warning">
                            Using offline categories (API unavailable)
                          </small>
                        )}
                        {validationErrors.category && (
                          <small className="text-danger">{validationErrors.category}</small>
                        )}
                      </div>
                    </div>
                  </div>

                  <div className="form-group">
                    <label>Description</label>
                    <textarea
                      name="description"
                      className="form-control"
                      rows={4}
                      value={formData.description}
                      onChange={handleInputChange}
                    />
                    {validationErrors.description && (
                      <small className="text-danger">{validationErrors.description}</small>
                    )}
                  </div>



                  <div className="form-group">
                    <label>Starting Price ($) *</label>
                    <input
                      type="number"
                      name="startingPrice"
                      className="form-control"
                      value={formData.startingPrice}
                      onChange={handleInputChange}
                      min="1"
                      step="0.01"
                      required
                    />
                    {validationErrors.startingPrice && (
                      <small className="text-danger">{validationErrors.startingPrice}</small>
                    )}
                  </div>

                  <div className="row">
                    <div className="col-md-6">
                      <div className="form-group">
                        <label>Auction Start Time *</label>
                        <input
                          type="datetime-local"
                          name="auctionStartTime"
                          className="form-control"
                          value={formData.auctionStartTime}
                          onChange={handleInputChange}
                          required
                        />
                        {validationErrors.auctionStartTime && (
                          <small className="text-danger">{validationErrors.auctionStartTime}</small>
                        )}
                      </div>
                    </div>
                    <div className="col-md-6">
                      <div className="form-group">
                        <label>Auction End Time *</label>
                        <input
                          type="datetime-local"
                          name="auctionEndTime"
                          className="form-control"
                          value={formData.auctionEndTime}
                          onChange={handleInputChange}
                          required
                        />
                        {validationErrors.auctionEndTime && (
                          <small className="text-danger">{validationErrors.auctionEndTime}</small>
                        )}
                      </div>
                    </div>
                  </div>

                  <div className="form-group">
                    <label>Artwork Images *</label>
                    <input
                      type="file"
                      className="form-control"
                      accept="image/*"
                      multiple
                      onChange={handleFileChange}
                      required
                    />
                    <small className="form-text text-muted">
                      You can select multiple images (JPG, PNG, GIF)
                    </small>
                    {images.length > 0 && (
                      <div className="mt-2">
                        <small className="text-success">
                          <i className="bi bi-check-circle"></i>
                          {images.length} image{images.length > 1 ? 's' : ''} selected
                        </small>
                        <div className="selected-files mt-1">
                          {images.map((file, index) => (
                            <small key={index} className="d-block text-muted">
                              • {file.name} ({(file.size / 1024 / 1024).toFixed(2)} MB)
                            </small>
                          ))}
                        </div>
                      </div>
                    )}
                  </div>

                  {submitError && (
                    <div className="alert alert-danger">
                      <i className="bi bi-exclamation-triangle"></i>
                      {submitError}
                    </div>
                  )}

                  <div className="form-actions">
                    <button
                      type="submit"
                      className="btn btn-primary btn-lg"
                      disabled={loading || loadingCategories}
                    >
                      {loading ? (
                        <>
                          <span className="spinner-border spinner-border-sm me-2" role="status"></span>
                          Uploading...
                        </>
                      ) : (
                        'Upload Artwork'
                      )}
                    </button>
                    <Link to="/my-artworks" className="btn btn-secondary btn-lg ms-3">
                      Cancel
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

export default UploadArtwork;
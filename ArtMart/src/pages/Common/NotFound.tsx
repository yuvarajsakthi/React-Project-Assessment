import React from 'react';
import { Link } from 'react-router-dom';

const NotFound: React.FC = () => {
  return (
    <div className="main-content">
      <div className="container">
        <div className="row justify-content-center">
          <div className="col-lg-8 col-md-10">
            <div className="text-center py-5" style={{ minHeight: '70vh', display: 'flex', flexDirection: 'column', justifyContent: 'center' }}>
              {/* 404 Icon */}
              <div className="mb-4">
                <i className="bi bi-exclamation-triangle" style={{ fontSize: '6rem', color: 'var(--primary-color)', opacity: 0.7 }}></i>
              </div>
              
              {/* 404 Number */}
              <h1 className="display-1 fw-bold text-primary mb-3" style={{ fontSize: '8rem', lineHeight: '1' }}>404</h1>
              
              {/* Title */}
              <h2 className="display-5 mb-3 text-dark">Page Not Found</h2>
              
              {/* Description */}
              <p className="lead text-muted mb-5 mx-auto" style={{ maxWidth: '500px' }}>
                The page you're looking for doesn't exist or has been moved. 
                Let's get you back to exploring amazing artworks!
              </p>
              
              {/* Action Buttons */}
              <div className="d-flex gap-3 justify-content-center flex-wrap">
                <Link to="/" className="btn btn-primary btn-lg px-4">
                  <i className="bi bi-house me-2"></i>
                  Back to Home
                </Link>
                <Link to="/auction" className="btn btn-outline-primary btn-lg px-4">
                  <i className="bi bi-palette me-2"></i>
                  Browse Auctions
                </Link>
              </div>
              
              {/* Additional Help */}
              <div className="mt-5 pt-4 border-top">
                <p className="text-muted mb-3">Need help? Try these popular pages:</p>
                <div className="d-flex gap-3 justify-content-center flex-wrap">
                  <Link to="/artists" className="text-decoration-none text-muted">
                    <i className="bi bi-people me-1"></i>Artists
                  </Link>
                  <Link to="/about-us" className="text-decoration-none text-muted">
                    <i className="bi bi-info-circle me-1"></i>About Us
                  </Link>
                  <Link to="/contact-us" className="text-decoration-none text-muted">
                    <i className="bi bi-envelope me-1"></i>Contact
                  </Link>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default NotFound;
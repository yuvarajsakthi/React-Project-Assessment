import React from 'react';
import { Link } from 'react-router-dom';

const HowToSell: React.FC = () => {
  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-4 mb-3">How to Sell Your Artwork</h2>
                <p className="lead text-muted">Join thousands of artists who trust ArtMart to showcase and sell their masterpieces</p>
              </div>
            </div>
          </div>

          <div className="row g-4 mb-5">
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">1</div>
                <h5>Create Your Account</h5>
                <p>Sign up as an artist and complete your profile with your artistic background and portfolio.</p>
              </div>
            </div>
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">2</div>
                <h5>Upload Your Artwork</h5>
                <p>Add high-quality images of your artwork with detailed descriptions, dimensions, and pricing.</p>
              </div>
            </div>
            <div className="col-lg-4 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">3</div>
                <h5>Set Your Price</h5>
                <p>Choose between fixed pricing or auction format. Set reserve prices for auction items.</p>
              </div>
            </div>
          </div>

          <div className="row g-4 mb-5">
            <div className="col-lg-6">
              <div className="settings-card">
                <h4 className="mb-3">Commission Structure</h4>
                <div className="artistic-content">
                  <ul>
                    <li>Standard Sales: 10% commission</li>
                    <li>Auction Sales: 15% commission</li>
                    <li>Premium Artists: 8% commission</li>
                    <li>No listing fees or hidden charges</li>
                  </ul>
                </div>
              </div>
            </div>
            <div className="col-lg-6">
              <div className="settings-card">
                <h4 className="mb-3">Payment & Shipping</h4>
                <div className="artistic-content">
                  <ul>
                    <li>Payments processed within 3-5 business days</li>
                    <li>Secure escrow system protects both parties</li>
                    <li>Shipping assistance and insurance available</li>
                    <li>Global reach to collectors worldwide</li>
                  </ul>
                </div>
              </div>
            </div>
          </div>

          <div className="row">
            <div className="col-12 text-center">
              <Link to="/register" className="primary-btn1 btn-hover">
                <span>Start Selling Today</span>
                <strong></strong>
              </Link>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default HowToSell;
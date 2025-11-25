import React from 'react';

const ContactUs: React.FC = () => {

  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-4 mb-3">Get in Touch</h2>
                <p className="lead text-muted">We'd love to hear from you. Send us a message and we'll respond as soon as possible.</p>
              </div>
            </div>
          </div>

          {/* Contact Info Cards */}
          <div className="row g-4 mb-5">
            <div className="col-lg-3 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-telephone"></i>
                </div>
                <h5>Phone</h5>
                <p><a href="tel:+919876543210" className="text-decoration-none">+91 98765 43210</a></p>
                <p><a href="tel:+918765432109" className="text-decoration-none">+91 87654 32109</a></p>
              </div>
            </div>
            
            <div className="col-lg-3 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-envelope"></i>
                </div>
                <h5>Email</h5>
                <p><a href="mailto:hello@artmart.com" className="text-decoration-none">hello@artmart.com</a></p>
                <p><a href="mailto:support@artmart.com" className="text-decoration-none">support@artmart.com</a></p>
              </div>
            </div>
            
            <div className="col-lg-3 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-clock"></i>
                </div>
                <h5>Business Hours</h5>
                <p>Monday - Friday</p>
                <p>9:30 AM - 6:30 PM IST</p>
              </div>
            </div>
            
            <div className="col-lg-3 col-md-6">
              <div className="dashboard-card text-center">
                <div className="card-icon">
                  <i className="bi bi-geo-alt"></i>
                </div>
                <h5>Location</h5>
                <p>Bangalore, Karnataka</p>
                <p>India</p>
              </div>
            </div>
          </div>


        </div>
      </div>
    </div>
  );
};

export default ContactUs;
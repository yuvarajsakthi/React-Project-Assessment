import React from 'react';
import { Link } from 'react-router-dom';


const PrivacyPolicy: React.FC = () => {
  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row justify-content-center">
            <div className="col-lg-10">
              <div className="settings-card">
                <div className="section-title text-center mb-4">
                  <h2 className="display-5 mb-3">Privacy Policy</h2>
                  <p className="lead text-muted">This Privacy Policy describes how ArtMart collects, uses, and protects your information when you use our service.</p>
                </div>

                <div className="artistic-content">
                  <h4>1. Information We Collect</h4>
                  <h5>Personal Information</h5>
                  <p>We may collect personally identifiable information that you provide to us, including:</p>
                  <ul>
                    <li>Name and contact information</li>
                    <li>Email address and phone number</li>
                    <li>Billing and shipping addresses</li>
                    <li>Payment information</li>
                    <li>Account credentials</li>
                  </ul>

                  <h5>Usage Data</h5>
                  <p>We automatically collect information about how you use our website, including:</p>
                  <ul>
                    <li>IP address and browser type</li>
                    <li>Pages visited and time spent</li>
                    <li>Device information</li>
                    <li>Cookies and similar technologies</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>2. How We Use Your Information</h4>
                  <p>We use your information to:</p>
                  <ul>
                    <li>Provide and maintain our services</li>
                    <li>Process transactions and payments</li>
                    <li>Send you updates about auctions and services</li>
                    <li>Improve our website and user experience</li>
                    <li>Comply with legal obligations</li>
                  </ul>

                  <h4>3. Information Sharing</h4>
                  <p>We do not sell or rent your personal information. We may share information:</p>
                  <ul>
                    <li>With service providers who help us operate our business</li>
                    <li>When required by law or to protect our rights</li>
                    <li>In connection with a business transfer or merger</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>4. Data Security</h4>
                  <p>We implement appropriate security measures to protect your personal information against unauthorized access, alteration, disclosure, or destruction.</p>

                  <h4>5. Cookies</h4>
                  <p>We use cookies to enhance your experience on our website. You can control cookie settings through your browser preferences.</p>

                  <h4>6. Your Rights</h4>
                  <p>You have the right to:</p>
                  <ul>
                    <li>Access and update your personal information</li>
                    <li>Request deletion of your data</li>
                    <li>Opt-out of marketing communications</li>
                    <li>Object to certain data processing</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>7. Children's Privacy</h4>
                  <p>Our service is not intended for children under 13. We do not knowingly collect personal information from children under 13.</p>

                  <h4>8. Changes to This Policy</h4>
                  <p>We may update this Privacy Policy from time to time. We will notify you of any changes by posting the new policy on this page.</p>

                  <h4>9. Contact Us</h4>
                  <p>If you have questions about this Privacy Policy, please contact us at <Link to="/contact-us">Contact Us</Link></p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default PrivacyPolicy;
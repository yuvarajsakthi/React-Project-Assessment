import React from 'react';
import { Link } from 'react-router-dom';

const TermsConditions: React.FC = () => {
  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row justify-content-center">
            <div className="col-lg-10">
              <div className="settings-card">
                <div className="section-title text-center mb-4">
                  <h2 className="display-5 mb-3">Terms and Conditions</h2>
                  <p className="lead text-muted">Welcome to ArtMart. These terms and conditions outline the rules and regulations for the use of ArtMart's Website and Services.</p>
                </div>

                <div className="artistic-content">
                  <h4>1. Acceptance of Terms</h4>
                  <p>By accessing and using this website, you accept and agree to be bound by the terms and provision of this agreement.</p>

                  <h4>2. Use License</h4>
                  <p>Permission is granted to temporarily download one copy of the materials on ArtMart's website for personal, non-commercial transitory viewing only.</p>
                  <ul>
                    <li>This is the grant of a license, not a transfer of title</li>
                    <li>Under this license you may not modify or copy the materials</li>
                    <li>Use the materials for any commercial purpose or for any public display</li>
                    <li>Attempt to reverse engineer any software contained on the website</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>3. Account Registration</h4>
                  <p>To participate in auctions, you must create an account and provide accurate information. You are responsible for maintaining the confidentiality of your account credentials.</p>

                  <h4>4. Auction Terms</h4>
                  <p>All auctions are conducted in good faith. By placing a bid, you agree to purchase the artwork at the winning bid amount.</p>
                  <ul>
                    <li>Bids are binding and cannot be retracted</li>
                    <li>Payment must be completed within 48 hours of auction end</li>
                    <li>Shipping costs are additional to the winning bid</li>
                    <li>All sales are final unless artwork is significantly misrepresented</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>5. Payment Terms</h4>
                  <p>We accept major credit cards and secure payment methods. All transactions are processed securely.</p>

                  <h4>6. Shipping and Returns</h4>
                  <p>Artworks will be carefully packaged and shipped within 5-7 business days. Returns are accepted only if the artwork is significantly different from its description.</p>

                  <h4>7. Intellectual Property</h4>
                  <p>All content on this website, including images, text, and logos, is protected by copyright and other intellectual property laws.</p>

                  <h4>8. Prohibited Uses</h4>
                  <p>You may not use our service:</p>
                  <ul>
                    <li>For any unlawful purpose or to solicit others to unlawful acts</li>
                    <li>To violate any international, federal, provincial, or state regulations, rules, laws, or local ordinances</li>
                    <li>To infringe upon or violate our intellectual property rights or the intellectual property rights of others</li>
                    <li>To harass, abuse, insult, harm, defame, slander, disparage, intimidate, or discriminate</li>
                  </ul>
                </div>

                <div className="artistic-content">
                  <h4>9. Limitation of Liability</h4>
                  <p>ArtMart shall not be liable for any indirect, incidental, special, consequential, or punitive damages resulting from your use of the service.</p>

                  <h4>10. Changes to Terms</h4>
                  <p>We reserve the right to modify these terms at any time. Changes will be effective immediately upon posting on the website.</p>

                  <h4>11. Contact Information</h4>
                  <p>If you have any questions about these Terms and Conditions, please contact us at <Link to="/contact-us">Contact Us</Link></p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default TermsConditions;
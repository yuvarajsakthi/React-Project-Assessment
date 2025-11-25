import { Link } from 'react-router-dom';
const HowToBid = () => {
  return (
    <div className="main-content">
      {/* How to Bid Section */}
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-4 mb-3">How to Bid on ArtMart</h2>
                <p className="lead text-muted">Learn the art of successful bidding and win amazing artworks</p>
              </div>
            </div>
          </div>

          {/* Getting Started */}
          <div className="row mb-5">
            <div className="col-12">
              <div className="about-content-wrap">
                <h3 className="mb-4"><i className="bi bi-play-circle me-2"></i> Getting Started</h3>
                <div className="row g-4">
                  <div className="col-md-4">
                    <div className="dashboard-card text-center">
                      <div className="card-icon">1</div>
                      <h5>Create Account</h5>
                      <p>Sign up as a bidder to participate in auctions</p>
                    </div>
                  </div>
                  <div className="col-md-4">
                    <div className="dashboard-card text-center">
                      <div className="card-icon">2</div>
                      <h5>Browse Artworks</h5>
                      <p>Explore our catalog of amazing artworks from talented artists</p>
                    </div>
                  </div>
                  <div className="col-md-4">
                    <div className="dashboard-card text-center">
                      <div className="card-icon">3</div>
                      <h5>Start Bidding</h5>
                      <p>Place your bids and compete with other art enthusiasts</p>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Bidding Process */}
          <div className="row mb-5">
            <div className="col-12">
              <div className="about-content-wrap">
                <h3 className="mb-4"><i className="bi bi-hammer me-2"></i> The Bidding Process</h3>
                <div className="feature-list">
                  <li>
                    <div className="icon">
                      <i className="bi bi-search"></i>
                    </div>
                    <div className="content">
                      <h5>1. Find Artwork</h5>
                      <p>Browse through active auctions in our Art Catalog. Use filters to find artworks by category, price range, or auction status.</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <i className="bi bi-info-circle"></i>
                    </div>
                    <div className="content">
                      <h5>2. Review Details</h5>
                      <p>Click on any artwork to view detailed information including artist details, artwork description, current bid, and auction end time.</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <i className="bi bi-currency-rupee"></i>
                    </div>
                    <div className="content">
                      <h5>3. Place Your Bid</h5>
                      <p>Enter your bid amount (must be higher than current bid) and confirm. You'll receive notifications about bid status.</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <i className="bi bi-trophy"></i>
                    </div>
                    <div className="content">
                      <h5>4. Win & Pay</h5>
                      <p>If you win, you'll be notified and can complete payment through our secure payment system.</p>
                    </div>
                  </li>
                </div>
              </div>
            </div>
          </div>

          {/* Bidding Strategies */}
          <div className="row mb-5">
            <div className="col-12">
              <div className="about-content-wrap">
                <h3 className="mb-4"><i className="bi bi-lightbulb me-2"></i> Bidding Strategies</h3>
                <div className="row g-4">
                  <div className="col-md-6">
                    <div className="testimonial-card">
                      <h5><i className="bi bi-clock-history me-2"></i> Early Bird Strategy</h5>
                      <p>Place your bid early to show interest and potentially discourage other bidders. Monitor the auction closely as it nears the end.</p>
                    </div>
                  </div>
                  <div className="col-md-6">
                    <div className="testimonial-card">
                      <h5><i className="bi bi-stopwatch me-2"></i> Last Minute Bidding</h5>
                      <p>Wait until the final moments to place your bid. This prevents others from having time to counter-bid, but requires precise timing.</p>
                    </div>
                  </div>
                  <div className="col-md-6">
                    <div className="testimonial-card">
                      <h5><i className="bi bi-calculator me-2"></i> Set Your Maximum</h5>
                      <p>Decide your maximum bid amount before the auction and stick to it. Don't get caught up in bidding wars that exceed your budget.</p>
                    </div>
                  </div>
                  <div className="col-md-6">
                    <div className="testimonial-card">
                      <h5><i className="bi bi-graph-up me-2"></i> Research Market Value</h5>
                      <p>Research similar artworks and the artist's previous sales to understand fair market value before bidding.</p>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Tips for Success */}
          <div className="row mb-5">
            <div className="col-12">
              <div className="about-content-wrap">
                <h3 className="mb-4"><i className="bi bi-star me-2"></i> Tips for Successful Bidding</h3>
                <div className="artistic-content">
                  <ul>
                    <li>Set a budget and stick to it</li>
                    <li>Research the artist and artwork history</li>
                    <li>Monitor auction end times carefully</li>
                    <li>Enable notifications for bid updates</li>
                    <li>Have your payment method ready</li>
                    <li>Read all terms and conditions</li>
                  </ul>
                </div>
              </div>
            </div>
          </div>

          {/* Payment Process */}
          <div className="row mb-5">
            <div className="col-12">
              <div className="about-content-wrap">
                <h3 className="mb-4"><i className="bi bi-credit-card me-2"></i> Payment Process</h3>
                <div className="row g-4">
                  <div className="col-md-6">
                    <div className="settings-card">
                      <h5>After Winning</h5>
                      <div className="artistic-content">
                        <ul>
                          <li>You'll receive a congratulations email</li>
                          <li>Artist will initiate the transaction</li>
                          <li>You'll get payment instructions via email</li>
                          <li>Complete payment within 48 hours</li>
                        </ul>
                      </div>
                    </div>
                  </div>
                  <div className="col-md-6">
                    <div className="settings-card">
                      <h5>Payment Methods</h5>
                      <div className="artistic-content">
                        <ul>
                          <li>UPI (Unified Payments Interface)</li>
                          <li>Secure online payment gateway</li>
                          <li>Digital receipt provided</li>
                          <li>Transaction tracking available</li>
                        </ul>
                      </div>
                    </div>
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

export default HowToBid;
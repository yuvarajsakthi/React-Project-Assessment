import paymentGateways from '../../assets/img/payment-gateways.jpg';

const Footer = () => {
  return (
    <footer className="footer-section">
      <div className="container">
        <div className="footer-menu-wrap">
          <div className="row gy-5">
            <div className="col-lg-4 col-md-6 col-sm-12">
              <div className="footer-content-area">
                <a href="/" className="footer-logo">
                  <span className="logo-text" style={{color: 'white', fontSize: '24px', fontWeight: '700'}}>ArtMart</span>
                </a>
                <p>
                  Discover extraordinary art through live auctions and curated collections. 
                  Connect with talented artists and collectors in our vibrant marketplace.
                </p>
                <ul className="social-list">
                  <li><a href="https://www.facebook.com/"><i className="bi bi-facebook"></i></a></li>
                  <li><a href="https://x.com/"><i className="bi bi-twitter-x"></i></a></li>
                  <li><a href="https://www.linkedin.com/"><i className="bi bi-linkedin"></i></a></li>
                  <li><a href="https://www.youtube.com/"><i className="bi bi-youtube"></i></a></li>
                  <li><a href="https://www.instagram.com/"><i className="bi bi-instagram"></i></a></li>
                </ul>
              </div>
            </div>
            
            <div className="col-lg-2 col-md-3 col-sm-6">
              <div className="footer-widget">
                <div className="widget-title"><h5>Explore</h5></div>
                <ul className="widget-list">
                  <li><a href="/artists">Artists</a></li>
                  <li><a href="/auction">Live Auctions</a></li>
                  <li><a href="/about-us">About Us</a></li>
                  <li><a href="/contact-us">Contact</a></li>
                </ul>
              </div>
            </div>
            
            <div className="col-lg-2 col-md-3 col-sm-6">
              <div className="footer-widget">
                <div className="widget-title"><h5>Help</h5></div>
                <ul className="widget-list">
                  <li><a href="/how-to-bid">How to Bid</a></li>
                  <li><a href="/how-to-sell">How to Sell</a></li>
                  <li><a href="/terms-conditions">Terms</a></li>
                  <li><a href="/privacy-policy">Privacy</a></li>
                </ul>
              </div>
            </div>
            
            <div className="col-lg-4 col-md-6 col-sm-12">
              <div className="payment-area">
                <h6>Secure Payments</h6>
                <div className="payment-options">
                  <img className="img-fluid" src={paymentGateways} alt="Payment Methods" />
                </div>
                <p style={{fontSize: '12px', color: '#888', marginTop: '10px'}}>Your transactions are protected with industry-standard encryption</p>
              </div>
            </div>
          </div>
        </div>
        
        <div className="footer-bottom">
          <div className="copyright-area">
            <p>©Copyright 2025 <a href="/">Artmart</a> | Developed By Yuvaraj</p>
          </div>
          <div className="footer-bottom-right">
            <ul>
              <li><a href="/terms-conditions">Terms & Conditions</a></li>
              <li><a href="/privacy-policy">Privacy Policy</a></li>
            </ul>
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
import React from 'react';
import aboutLeft from '../../assets/img/about-left.webp';
import aboutRight from '../../assets/img/about-right.webp';
import artisticMain from '../../assets/img/artistic-main.webp';
import featureIcon1 from '../../assets/img/feature-icon1.webp';
import featureIcon2 from '../../assets/img/feature-icon2.webp';
import featureIcon3 from '../../assets/img/feature-icon3.webp';
import featureIcon4 from '../../assets/img/feature-icon4.webp';
import featureMain from '../../assets/img/feature-main.webp';

const AboutUs: React.FC = () => {
  return (
    <div className="main-content">
      <div className="discover-section mb-120 pt-120">
        <div className="container">
          <div className="row gy-4">
            <div className="col-lg-6">
              <div className="discover-content">
                <h3>Discover Our Essence</h3>
                <div className="content">
                  <p>At Artmart, we are passionate art enthusiasts dedicated to connecting artists and collectors through dynamic and exciting auctions. Our platform celebrates the creativity and diversity of artists from around the world, providing a space where their works can be appreciated and acquired by</p>
                  <ul>
                    <li>Integrity</li>
                    <li>Accessibility</li>
                    <li>Diversity</li>
                    <li>Support</li>
                  </ul>
                </div>
              </div>
              <div className="countdown-wrap">
                <ul className="countdown-list">
                  <li className="single-countdown">
                    <div className="number">
                      <h3 className="counter">75</h3>
                      <strong>K</strong>
                    </div>
                    <span>Customers</span>
                  </li>
                  <li className="single-countdown">
                    <div className="number">
                      <h3 className="counter">1.8</h3>
                      <strong>K</strong>
                    </div>
                    <span>Collections</span>
                  </li>
                  <li className="single-countdown">
                    <div className="number">
                      <h3 className="counter">900</h3>
                      <strong></strong>
                    </div>
                    <span>Auctions</span>
                  </li>
                  <li className="single-countdown">
                    <div className="number">
                      <h3 className="counter">1.2</h3>
                      <strong>K</strong>
                    </div>
                    <span>Bidders</span>
                  </li>
                </ul>
              </div>
            </div>
            <div className="col-lg-6">
              <div className="discover-section-image">
                <div className="row g-2">
                  <div className="col-lg-6">
                    <img src={aboutLeft} alt="Left Image" />
                  </div>
                  <div className="col-lg-6">
                    <img src={aboutRight} alt="Right Image" />
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="home1-artistic-section mb-120">
        <div className="container">
          <div className="row gy-md-5 g-4">
            <div className="col-lg-7">
              <div className="artistic-img">
                <img src={artisticMain} alt="Main Image" />
              </div>
            </div>
            <div className="col-lg-5">
              <div className="artistic-content">
                <h3>Our Artistic Endeavor</h3>
                <p>At Artmart, our mission is to revolutionize the art experience We are committed to:</p>
                <ul>
                  <li>Empowering Artists</li>
                  <li>Connecting Collectors</li>
                  <li>Fostering Diversity</li>
                  <li>Ensuring Integrity</li>
                  <li>Building Community</li>
                </ul>
                <p>We believe that art has the power to inspire, transform, and connect people. Our goal is to bring this power to life by creating.</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="home1-feature-section mb-120">
        <div className="container">
          <div className="row gy-lg-0 gy-5 justify-content-between">
            <div className="col-xl-6 col-lg-7 d-flex align-items-lg-end">
              <div className="feature-content">
                <div className="section-title">
                  <h3>What Makes Us Special</h3>
                  <p>An unparalleled art auction experience where quality, integrity, and passion for art come together.</p>
                </div>
                <ul className="feature-list">
                  <li>
                    <div className="icon">
                      <img src={featureIcon1} alt="Support Artists" />
                    </div>
                    <div className="content">
                      <h5>Support Artists</h5>
                      <p>supporting their creative endeavors them continue to produce extraordinary works.</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <img src={featureIcon2} alt="Secure Transactions" />
                    </div>
                    <div className="content">
                      <h5>Secure Transactions</h5>
                      <p>We connect artists and collectors from around the world</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <img src={featureIcon3} alt="User-Friendly Platform" />
                    </div>
                    <div className="content">
                      <h5>User-Friendly Platform</h5>
                      <p>Our website is designed for ease of use</p>
                    </div>
                  </li>
                  <li>
                    <div className="icon">
                      <img src={featureIcon4} alt="Seamless Experience" />
                    </div>
                    <div className="content">
                      <h5>Seamless Experience</h5>
                      <p>We connect artists and collectors from around the world</p>
                    </div>
                  </li>
                </ul>
              </div>
            </div>
            <div className="col-lg-5 position-relative">
              <div className="feature-img">
                <img src={featureMain} alt="Main Image" />
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AboutUs;
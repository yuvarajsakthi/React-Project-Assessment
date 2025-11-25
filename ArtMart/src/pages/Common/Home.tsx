import React, { useState, useEffect } from 'react';
import '../../assets/styles/home.css';
import bannerImg1 from '../../assets/img/Home1.webp';
import bannerImg2 from '../../assets/img/Home2.webp';
import aboutImg1 from '../../assets/img/Home3.webp';
import aboutImg2 from '../../assets/img/Home4.webp';
import artisticImg from '../../assets/img/Home5.webp';
import featureIcon1 from '../../assets/img/feature-icon1.webp';
import featureIcon2 from '../../assets/img/feature-icon2.webp';
import featureIcon3 from '../../assets/img/feature-icon3.webp';
import featureIcon4 from '../../assets/img/feature-icon4.webp';
import featureMain from '../../assets/img/Home6.webp';

const Home: React.FC = () => {
  const [currentSlide, setCurrentSlide] = useState(0);
  const slides = [bannerImg1, bannerImg2];

  useEffect(() => {
    const interval = setInterval(() => {
      setCurrentSlide(prev => (prev + 1) % slides.length);
    }, 5000);
    return () => clearInterval(interval);
  }, [slides.length]);
  return (
    <div className="main-content">
      <div className="home1-banner-section mb-120">
        <div className="banner-carousel">
          {slides.map((slide, index) => (
            <div 
              key={index}
              className={`banner-slide ${index === currentSlide ? 'active' : ''}`} 
              style={{
                backgroundImage: `linear-gradient(180deg, rgba(0, 0, 0, 0.46) 0%, rgba(0, 0, 0, 0.46) 100%), url(${slide})`
              }}
            ></div>
          ))}
        </div>
        <div className="banner-wrapper">
          <div className="container">
            <div className="row">
              <div className="col-xxl-7 col-lg-8">
                <div className="banner-content">
                  <h1>Art That Speaks To Your Soul</h1>
                  <p>
                    Unlock a world of imagination with our curated collection of
                    original artworks. From bold abstracts to serene landscapes,
                    discover pieces that inspire, captivate.
                  </p>
                  <a href="/auction" className="primary-btn1 btn-hover">
                    <span>Explore Now</span>
                    <strong></strong>
                  </a>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div className="pagination-area">
          <div className="carousel-pagination">
            {slides.map((_, index) => (
              <button 
                key={index}
                className={`pagination-dot ${index === currentSlide ? 'active' : ''}`}
                onClick={() => setCurrentSlide(index)}
              ></button>
            ))}
          </div>
        </div>
      </div>

      <div className="home1-about-section mb-120">
        <div className="container">
          <div className="row align-items-end">
            <div className="col-xl-8">
              <div className="about-content-wrap">
                <div className="row g-4">
                  <div className="col-lg-6">
                    <div className="about-img">
                      <img src={aboutImg1} alt="Left Image" />
                    </div>
                  </div>
                  <div className="col-lg-6">
                    <div className="about-content">
                      <h3>Discover Our Essence</h3>
                      <p>
                        At Artmart, we are passionate art enthusiasts dedicated
                        to connecting artists and collectors through dynamic and
                        exciting auctions. Our platform celebrates the
                        creativity and diversity of artists from around the
                        world, providing a space where their works can be
                        appreciated and acquired by
                      </p>
                      <ul>
                        <li>Integrity</li>
                        <li>Diversity</li>
                        <li>Accessibility</li>
                        <li>Support</li>
                      </ul>
                      <a href="/about-us" className="learn-btn d-xl-none d-flex" style={{backgroundColor: 'var(--primary-color)'}}>Learn More</a>
                    </div>
                  </div>
                </div>
                <div className="row">
                  <div className="col-xl-9 col-lg-8">
                    <div className="countdown-wrap">
                      <ul className="countdown-list">
                        <li className="single-countdown">
                          <div className="number">
                            <h3 className="counter">65</h3>
                            <strong>K</strong>
                          </div>
                          <span>Customers</span>
                        </li>
                        <li className="single-countdown">
                          <div className="number">
                            <h3 className="counter">1.5</h3>
                            <strong>K</strong>
                          </div>
                          <span>Collections</span>
                        </li>
                        <li className="single-countdown">
                          <div className="number">
                            <h3 className="counter">800</h3>
                            <strong></strong>
                          </div>
                          <span>Auctions</span>
                        </li>
                        <li className="single-countdown">
                          <div className="number">
                            <h3 className="counter">1</h3>
                            <strong>K</strong>
                          </div>
                          <span>Bidders</span>
                        </li>
                      </ul>
                    </div>
                  </div>
                </div>
              </div>
            </div>
            <div className="col-xl-4">
              <div className="about-img-wrap d-xl-block d-none">
                <img src={aboutImg2} alt="Right Image" />
                <a href="/about-us" className="learn-btn" style={{backgroundColor: 'var(--primary-color)'}}>Learn More</a>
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
                <img src={artisticImg} alt="Main Image" />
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

export default Home;
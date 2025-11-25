import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import '../../assets/styles/notification-icon.css';
import { useAuthStore } from '../../store/authStore';
import { useThemeStore } from '../../store/themeStore';
import { APP_ROUTES } from '../../config/constants';
import { useLocation } from 'react-router-dom';
import NotificationIcon from '../../components/NotificationIcon';
const Header = () => {
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);
  const [isResourcesDropdownOpen, setIsResourcesDropdownOpen] = useState(false);
  const { user, isAuthenticated, logout } = useAuthStore();
  const { theme, toggleTheme } = useThemeStore();
  const { pathname: currentPath } = useLocation();
  
  const isDarkMode = theme === 'dark';
  
  const isActiveRoute = (route: string) => {
    return currentPath === route || currentPath.startsWith(route + '/');
  };
  
  const closeMobileMenu = () => {
    setIsMobileMenuOpen(false);
  };
  
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      const target = event.target as Element;
      if (isMobileMenuOpen && !target.closest('.main-menu') && !target.closest('.mobile-menu-btn')) {
        closeMobileMenu();
      }
    };

    if (isMobileMenuOpen) {
      document.addEventListener('click', handleClickOutside);
    }

    return () => {
      document.removeEventListener('click', handleClickOutside);
    };
  }, [isMobileMenuOpen]);

  return (
    <>
      <div className="topbar">
        <div className="container">
          <div className="topbar-wrap">
            <div className="header-logo">
              <Link to={isAuthenticated ? (user?.isArtist ? APP_ROUTES.ARTIST_DASHBOARD : APP_ROUTES.BIDDER_DASHBOARD) : APP_ROUTES.HOME}>
                <span className="logo-text">ArtMart</span>
              </Link>
            </div>
            <div className="brand-tagline">
              <div className="tagline-content">
                <h2 className="tagline-text">Discover Extraordinary Art</h2>
                <p className="tagline-subtitle">Where creativity meets collectors</p>
              </div>
            </div>
            <div className="topbar-right">
              <button onClick={toggleTheme} className="theme-toggle-btn">
                <i className={`bi ${isDarkMode ? 'bi-sun' : 'bi-moon'}`}></i>
              </button>
              {isAuthenticated ? (
                <div className="user-menu">
                  <div className="user-info">
                    <span className="user-name">Welcome, {user?.firstName}</span>
                    {user?.isArtist ? (
                      <span className="user-role"><i className="fas fa-palette"></i> Artist</span>
                    ) : isAuthenticated ? (
                      <span className="user-role"><i className="fas fa-gavel"></i> Bidder</span>
                    ) : null}
                  </div>
                  <button onClick={logout} className="btn btn-outline-danger">
                    Logout
                  </button>
                </div>
              ) : (
                <div className="auth-buttons">
                  <Link to={APP_ROUTES.LOGIN} className="btn btn-outline-primary">Login</Link>
                  <Link to={APP_ROUTES.REGISTER} className="btn btn-primary">Register</Link>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      <header className="header-area">
        <div className="container d-flex align-items-center justify-content-between">
          <div className="header-logo d-lg-none d-block">
            <Link to={isAuthenticated ? (user?.isArtist ? APP_ROUTES.ARTIST_DASHBOARD : APP_ROUTES.BIDDER_DASHBOARD) : APP_ROUTES.HOME}>
              <span className="logo-text">ArtMart</span>
            </Link>
          </div>
          {isMobileMenuOpen && (
            <div className="mobile-menu-overlay" onClick={closeMobileMenu}></div>
          )}
          <div className={`main-menu ${isMobileMenuOpen ? 'show-menu' : ''}`}>
            <div className="mobile-logo-area">
              <Link to={isAuthenticated ? (user?.isArtist ? APP_ROUTES.ARTIST_DASHBOARD : APP_ROUTES.BIDDER_DASHBOARD) : APP_ROUTES.HOME} className="mobile-logo-wrap">
                <span className="logo-text">ArtMart</span>
              </Link>
            </div>
            <ul className="menu-list">
              {!isAuthenticated ? (
                <>
                  <li className={isActiveRoute(APP_ROUTES.HOME) ? 'active' : ''}>
                    <Link to={APP_ROUTES.HOME} onClick={closeMobileMenu}>Home</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.AUCTION) ? 'active' : ''}>
                    <Link to={APP_ROUTES.AUCTION} onClick={closeMobileMenu}>Auctions</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.ARTISTS) ? 'active' : ''}>
                    <Link to={APP_ROUTES.ARTISTS} onClick={closeMobileMenu}>Artists</Link>
                  </li>
                </>
              ) : user?.isArtist ? (
                <>
                  <li className={isActiveRoute(APP_ROUTES.ARTIST_DASHBOARD) ? 'active' : ''}>
                    <Link to={APP_ROUTES.ARTIST_DASHBOARD} onClick={closeMobileMenu}>Dashboard</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.MY_ARTWORKS) ? 'active' : ''}>
                    <Link to={APP_ROUTES.MY_ARTWORKS} onClick={closeMobileMenu}>My Artworks</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.UPLOAD_ARTWORK) ? 'active' : ''}>
                    <Link to={APP_ROUTES.UPLOAD_ARTWORK} onClick={closeMobileMenu}>Upload</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.MY_SALES) ? 'active' : ''}>
                    <Link to={APP_ROUTES.MY_SALES} onClick={closeMobileMenu}>Sales</Link>
                  </li>
                </>
              ) : (
                <>
                  <li className={isActiveRoute(APP_ROUTES.BIDDER_DASHBOARD) ? 'active' : ''}>
                    <Link to={APP_ROUTES.BIDDER_DASHBOARD} onClick={closeMobileMenu}>Dashboard</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.AUCTION) ? 'active' : ''}>
                    <Link to={APP_ROUTES.AUCTION} onClick={closeMobileMenu}>Auctions</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.MY_BIDS) ? 'active' : ''}>
                    <Link to={APP_ROUTES.MY_BIDS} onClick={closeMobileMenu}>My Bids</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.MY_PURCHASES) ? 'active' : ''}>
                    <Link to={APP_ROUTES.MY_PURCHASES} onClick={closeMobileMenu}>Payments</Link>
                  </li>
                  <li className={isActiveRoute(APP_ROUTES.ARTISTS) ? 'active' : ''}>
                    <Link to={APP_ROUTES.ARTISTS} onClick={closeMobileMenu}>Artists</Link>
                  </li>
                </>
              )}
              <li className="dropdown dropdown-toggle" 
                  onMouseEnter={() => setIsResourcesDropdownOpen(true)}
                  onMouseLeave={() => setIsResourcesDropdownOpen(false)}>
                <a href="#">Resources</a>
                <ul className={`dropdown-menu ${isResourcesDropdownOpen ? 'show' : ''}`}>
                  {isAuthenticated && (
                    <li><Link to={APP_ROUTES.SETTINGS} onClick={closeMobileMenu}>Settings</Link></li>
                  )}
                  {user?.isArtist ? (
                    <li><Link to={APP_ROUTES.HOW_TO_SELL} onClick={closeMobileMenu}>How to Sell</Link></li>
                  ) : isAuthenticated ? (
                    <li><Link to={APP_ROUTES.HOW_TO_BID} onClick={closeMobileMenu}>How to Bid</Link></li>
                  ) : null}
                  <li><Link to={APP_ROUTES.CONTACT_US} onClick={closeMobileMenu}>Contact Us</Link></li>
                  <li><Link to={APP_ROUTES.ABOUT_US} onClick={closeMobileMenu}>About Us</Link></li>
                  <li><Link to={APP_ROUTES.TERMS_CONDITIONS} onClick={closeMobileMenu}>Terms</Link></li>
                  <li><Link to={APP_ROUTES.PRIVACY_POLICY} onClick={closeMobileMenu}>Privacy</Link></li>
                </ul>
              </li>
            </ul>

            <div className="btn-area">
              {isAuthenticated ? (
                <div className="user-menu mobile">
                  <span className="user-name">Welcome, {user?.firstName}</span>
                  {user?.isArtist ? (
                    <div className="artist-badge">
                      <i className="fas fa-palette"></i> Artist
                    </div>
                  ) : isAuthenticated ? (
                    <div className="bidder-badge">
                      <i className="fas fa-gavel"></i> Bidder
                    </div>
                  ) : null}
                  <button onClick={() => { logout(); closeMobileMenu(); }} className="header-btn btn-hover logout-btn" aria-label="Logout">
                    <span>Logout</span>
                  </button>
                </div>
              ) : (
                <div className="auth-buttons mobile">
                  <Link to={APP_ROUTES.LOGIN} className="login-btn" onClick={closeMobileMenu}>
                    <span>Login</span>
                  </Link>
                  <Link to={APP_ROUTES.REGISTER} className="register-btn" onClick={closeMobileMenu}>
                    <span>Register</span>
                  </Link>
                </div>
              )}
            </div>
          </div>
          <div className="nav-right">
            <button className="dark-light-switch d-lg-none d-block" onClick={toggleTheme}>
              <i className={`bi ${isDarkMode ? 'bi-sun' : 'bi-moon'}`}></i>
            </button>
            {!isAuthenticated && (
              <div className="auth-buttons d-lg-none d-flex">
                <Link to={APP_ROUTES.LOGIN} className="login-btn">
                  <span>Login</span>
                </Link>
                <Link to={APP_ROUTES.REGISTER} className="register-btn">
                  <span>Register</span>
                </Link>
              </div>
            )}
            {isAuthenticated && (
              <NotificationIcon />
            )}
            <button 
              className={`mobile-menu-btn ${isMobileMenuOpen ? 'active' : ''}`} 
              onClick={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
              aria-label="Toggle mobile menu"
            >
              <span></span>
            </button>
          </div>
        </div>
      </header>
    </>
  );
};

export default Header;
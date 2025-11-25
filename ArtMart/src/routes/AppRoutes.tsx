import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { lazy, Suspense } from 'react';
import { useAuthStore } from '../store/authStore';
import { APP_ROUTES } from '../config/constants';
import AuthGuard from '../guards/AuthGuard';
import BidderGuard from '../guards/BidderGuard';
import ArtistGuard from '../guards/ArtistGuard';

import PageLayout from '../layout/PageLayout/PageLayout';

// Lazy load pages
const Home = lazy(() => import('../pages/Common/Home'));
const Login = lazy(() => import('../pages/Auth/Login'));
const Register = lazy(() => import('../pages/Auth/Register'));
const ForgotPassword = lazy(() => import('../pages/Auth/ForgotPassword'));
const Auction = lazy(() => import('../pages/Common/Auction'));
const Artists = lazy(() => import('../pages/Artist/Artists'));
const ArtistDetail = lazy(() => import('../pages/Artist/ArtistDetail'));
const ArtistDashboard = lazy(() => import('../pages/Artist/ArtistDashboard'));

const UploadArtwork = lazy(() => import('../pages/Artist/UploadArtwork'));
const MyArtworks = lazy(() => import('../pages/Artist/MyArtworks'));
const MySales = lazy(() => import('../pages/Artist/MySales'));
const BidderDashboard = lazy(() => import('../pages/Bidder/BidderDashboard'));
const Bids = lazy(() => import('../pages/Bidder/Bids'));

const MyPurchases = lazy(() => import('../pages/Bidder/MyPurchases'));

const Notifications = lazy(() => import('../pages/Common/Notifications'));
const Settings = lazy(() => import('../pages/Common/Settings'));
const ContactUs = lazy(() => import('../pages/Common/ContactUs'));
const AboutUs = lazy(() => import('../pages/Common/AboutUs'));
const HowToSell = lazy(() => import('../pages/Common/HowToSell'));
const HowToBid = lazy(() => import('../pages/Common/HowToBid'));
const TermsConditions = lazy(() => import('../pages/Common/TermsConditions'));
const PrivacyPolicy = lazy(() => import('../pages/Common/PrivacyPolicy'));
const NotFound = lazy(() => import('../pages/Common/NotFound'));

const AppRoutesContent = () => {
  const { isAuthenticated } = useAuthStore();

  return (
    <Suspense fallback={<div>Loading...</div>}>
      <Routes>
        {/* Auth routes with PageLayout for full window */}
        <Route path={APP_ROUTES.LOGIN} element={
          isAuthenticated ? <Navigate to={APP_ROUTES.DASHBOARD} replace /> : 
          <PageLayout><Login /></PageLayout>
        } />
        <Route path={APP_ROUTES.REGISTER} element={
          isAuthenticated ? <Navigate to={APP_ROUTES.DASHBOARD} replace /> : 
          <PageLayout><Register /></PageLayout>
        } />
        <Route path="/forgot-password" element={
          isAuthenticated ? <Navigate to={APP_ROUTES.DASHBOARD} replace /> : 
          <PageLayout><ForgotPassword /></PageLayout>
        } />

        {/* Public routes with PageLayout */}
        <Route path={APP_ROUTES.HOME} element={
          isAuthenticated ? <Navigate to={APP_ROUTES.DASHBOARD} replace /> : <PageLayout><Home /></PageLayout>
        } />
        <Route path={APP_ROUTES.AUCTION} element={<PageLayout><Auction /></PageLayout>} />
        <Route path={APP_ROUTES.ARTISTS} element={<PageLayout><Artists /></PageLayout>} />
        <Route path="/artists/:artistId" element={
          <AuthGuard>
            <PageLayout><ArtistDetail /></PageLayout>
          </AuthGuard>
        } />

        <Route path={APP_ROUTES.CONTACT_US} element={<PageLayout><ContactUs /></PageLayout>} />
        <Route path={APP_ROUTES.ABOUT_US} element={<PageLayout><AboutUs /></PageLayout>} />

        <Route path={APP_ROUTES.TERMS_CONDITIONS} element={<PageLayout><TermsConditions /></PageLayout>} />
        <Route path={APP_ROUTES.PRIVACY_POLICY} element={<PageLayout><PrivacyPolicy /></PageLayout>} />
        <Route path={APP_ROUTES.HOW_TO_SELL} element={<PageLayout><HowToSell /></PageLayout>} />
        <Route path={APP_ROUTES.HOW_TO_BID} element={<PageLayout><HowToBid /></PageLayout>} />

        {/* Protected routes with PageLayout */}
        <Route path={APP_ROUTES.DASHBOARD} element={
          <AuthGuard>
            <Navigate to={APP_ROUTES.BIDDER_DASHBOARD} replace />
          </AuthGuard>
        } />
        <Route path={APP_ROUTES.BIDDER_DASHBOARD} element={
          <BidderGuard>
            <PageLayout><BidderDashboard /></PageLayout>
          </BidderGuard>
        } />
        <Route path={APP_ROUTES.ARTIST_DASHBOARD} element={
          <ArtistGuard>
            <PageLayout><ArtistDashboard /></PageLayout>
          </ArtistGuard>
        } />
        <Route path={APP_ROUTES.MY_BIDS} element={
          <BidderGuard>
            <PageLayout><Bids /></PageLayout>
          </BidderGuard>
        } />

        <Route path={APP_ROUTES.MY_PURCHASES} element={
          <BidderGuard>
            <PageLayout><MyPurchases /></PageLayout>
          </BidderGuard>
        } />



        <Route path={APP_ROUTES.UPLOAD_ARTWORK} element={
          <ArtistGuard>
            <PageLayout><UploadArtwork /></PageLayout>
          </ArtistGuard>
        } />
        <Route path={APP_ROUTES.MY_ARTWORKS} element={
          <ArtistGuard>
            <PageLayout><MyArtworks /></PageLayout>
          </ArtistGuard>
        } />
        <Route path={APP_ROUTES.MY_SALES} element={
          <ArtistGuard>
            <PageLayout><MySales /></PageLayout>
          </ArtistGuard>
        } />

        <Route path={APP_ROUTES.NOTIFICATIONS} element={
          <AuthGuard>
            <PageLayout><Notifications /></PageLayout>
          </AuthGuard>
        } />

        <Route path={APP_ROUTES.SETTINGS} element={
          <AuthGuard>
            <PageLayout><Settings /></PageLayout>
          </AuthGuard>
        } />

        <Route path="*" element={<PageLayout><NotFound /></PageLayout>} />
      </Routes>
    </Suspense>
  );
};

const AppRoutes = () => {
  return (
    <Router>
      <AppRoutesContent />
    </Router>
  );
};

export default AppRoutes;
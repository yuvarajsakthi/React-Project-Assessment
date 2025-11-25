import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import { APP_ROUTES } from '../config/constants';

interface BidderGuardProps {
  children: React.ReactNode;
  redirectTo?: string;
}

const BidderGuard = ({ children, redirectTo = APP_ROUTES.LOGIN }: BidderGuardProps) => {
  const { isAuthenticated, user } = useAuthStore();

  if (!isAuthenticated) {
    return <Navigate to={redirectTo} replace />;
  }

  if (!user?.isBidder) {
    return <Navigate to={APP_ROUTES.DASHBOARD} replace />;
  }

  return <>{children}</>;
};

export default BidderGuard;
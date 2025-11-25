import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import { APP_ROUTES } from '../config/constants';

interface ArtistGuardProps {
  children: React.ReactNode;
  redirectTo?: string;
}

const ArtistGuard = ({ children, redirectTo = APP_ROUTES.LOGIN }: ArtistGuardProps) => {
  const { isAuthenticated, user } = useAuthStore();

  if (!isAuthenticated) {
    return <Navigate to={redirectTo} replace />;
  }

  if (!user?.isArtist) {
    return <Navigate to={APP_ROUTES.DASHBOARD} replace />;
  }

  return <>{children}</>;
};

export default ArtistGuard;
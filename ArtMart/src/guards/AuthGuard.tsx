import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import { APP_ROUTES } from '../config/constants';


interface AuthGuardProps {
  children: React.ReactNode;
  redirectTo?: string;
}

const AuthGuard = ({ children, redirectTo = APP_ROUTES.LOGIN }: AuthGuardProps) => {
  const { isAuthenticated } = useAuthStore();

  return isAuthenticated ? <>{children}</> : <Navigate to={redirectTo} replace />;
};

export default AuthGuard;
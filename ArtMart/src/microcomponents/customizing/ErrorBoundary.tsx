import React, { type ReactNode } from 'react';
import { ErrorBoundary as ReactErrorBoundary } from 'react-error-boundary';

interface Props {
  children: ReactNode;
  fallback?: ReactNode;
}

const ErrorFallback = ({ error, resetErrorBoundary }: { error: Error; resetErrorBoundary: () => void }) => {
  return (
    <div className="error-boundary" style={{
      display: 'flex',
      flexDirection: 'column',
      alignItems: 'center',
      justifyContent: 'center',
      minHeight: '400px',
      padding: '2rem',
      textAlign: 'center',
      backgroundColor: '#f8f9fa',
      border: '1px solid #dee2e6',
      borderRadius: '8px',
      margin: '2rem'
    }}>
      <div style={{ fontSize: '4rem', marginBottom: '1rem', color: '#dc3545' }}>⚠️</div>
      <h2 style={{ color: '#dc3545', marginBottom: '1rem' }}>Oops! Something went wrong</h2>
      <p style={{ color: '#6c757d', marginBottom: '2rem', maxWidth: '500px' }}>
        We encountered an unexpected error. This might be a temporary issue.
      </p>
      <div style={{ display: 'flex', gap: '1rem', flexWrap: 'wrap', justifyContent: 'center' }}>
        <button 
          onClick={resetErrorBoundary}
          style={{
            padding: '0.75rem 1.5rem',
            backgroundColor: '#007bff',
            color: 'white',
            border: 'none',
            borderRadius: '4px',
            cursor: 'pointer',
            fontSize: '1rem'
          }}
        >
          Try Again
        </button>
        <button 
          onClick={() => window.location.reload()}
          style={{
            padding: '0.75rem 1.5rem',
            backgroundColor: '#6c757d',
            color: 'white',
            border: 'none',
            borderRadius: '4px',
            cursor: 'pointer',
            fontSize: '1rem'
          }}
        >
          Reload Page
        </button>
      </div>
      {import.meta.env.NODE_ENV === 'development' && (
        <details style={{ marginTop: '2rem', textAlign: 'left', width: '100%', maxWidth: '600px' }}>
          <summary style={{ cursor: 'pointer', color: '#dc3545', fontWeight: 'bold' }}>Error Details (Development)</summary>
          <pre style={{
            backgroundColor: '#f8f9fa',
            padding: '1rem',
            borderRadius: '4px',
            overflow: 'auto',
            fontSize: '0.875rem',
            color: '#495057',
            marginTop: '0.5rem'
          }}>
            {error.toString()}
          </pre>
        </details>
      )}
    </div>
  );
};

const ErrorBoundary: React.FC<Props> = ({ children, fallback }) => {
  return (
    <ReactErrorBoundary
      FallbackComponent={fallback ? () => <>{fallback}</> : ErrorFallback}
      onError={(error, errorInfo) => {
        console.error('Error caught by boundary:', error, errorInfo);
      }}
    >
      {children}
    </ReactErrorBoundary>
  );
};

export default ErrorBoundary;
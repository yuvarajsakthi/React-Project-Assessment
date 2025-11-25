import { useState, useRef, useEffect, type CSSProperties } from 'react';

interface LazyImgProps {
  src: string;
  alt: string;
  className?: string;
  placeholder?: string;
  style?: CSSProperties;
  onError?: () => void;
  eager?: boolean;
  preload?: boolean;
}

const LazyImg = ({ src, alt, className = '', placeholder = '/uploads/placeholder.jpg', style, onError, eager = false, preload = false }: LazyImgProps) => {
  const [isLoaded, setIsLoaded] = useState(false);
  const [isInView, setIsInView] = useState(false);
  const [hasError, setHasError] = useState(false);
  const imgRef = useRef<HTMLImageElement>(null);

  useEffect(() => {
    if (eager) {
      setIsInView(true);
      return;
    }

    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry.isIntersecting) {
          setIsInView(true);
          observer.disconnect();
        }
      },
      { threshold: 0.1 }
    );

    if (imgRef.current) {
      observer.observe(imgRef.current);
    }

    return () => observer.disconnect();
  }, [eager]);

  useEffect(() => {
    if (preload && src) {
      const img = new Image();
      img.src = src;
    }
  }, [preload, src]);

  const handleLoad = () => {
    setIsLoaded(true);
    setHasError(false);
  };

  const handleError = () => {
    setHasError(true);
    setIsLoaded(true);
    onError?.();
  };

  const getImageSrc = () => {
    if (!isInView) return placeholder;
    if (hasError) return placeholder;
    return src || placeholder;
  };

  return (
    <img
      ref={imgRef}
      src={getImageSrc()}
      alt={alt}
      className={`lazy-img ${className} ${isLoaded ? 'loaded' : 'loading'} ${hasError ? 'error' : ''}`}
      style={style}
      onLoad={handleLoad}
      onError={handleError}
      loading={eager ? "eager" : "lazy"}
    />
  );
};

export default LazyImg;
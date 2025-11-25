const CardSkeleton = ({ count = 1 }: { count?: number }) => {
  return (
    <>
      {Array.from({ length: count }).map((_, index) => (
        <div key={index} className="card skeleton-card">
          <div className="skeleton-image"></div>
          <div className="card-body">
            <div className="skeleton-text skeleton-title"></div>
            <div className="skeleton-text skeleton-subtitle"></div>
            <div className="skeleton-text skeleton-price"></div>
          </div>
        </div>
      ))}
    </>
  );
};

export default CardSkeleton;
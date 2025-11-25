const DashboardSkeleton = () => {
  return (
    <div className="dashboard-skeleton">
      <div className="container">
        <div className="row">
          <div className="col-12">
            <div className="skeleton-text skeleton-title mb-4"></div>
          </div>
        </div>
        
        <div className="row mb-4">
          {Array.from({ length: 4 }).map((_, index) => (
            <div key={index} className="col-lg-3 col-md-6 mb-3">
              <div className="card skeleton-card">
                <div className="card-body">
                  <div className="skeleton-text skeleton-subtitle mb-2"></div>
                  <div className="skeleton-text skeleton-price"></div>
                </div>
              </div>
            </div>
          ))}
        </div>

        <div className="row">
          <div className="col-lg-8">
            <div className="card skeleton-card">
              <div className="card-header">
                <div className="skeleton-text skeleton-subtitle"></div>
              </div>
              <div className="card-body">
                <div className="row">
                  {Array.from({ length: 6 }).map((_, index) => (
                    <div key={index} className="col-md-4 mb-3">
                      <div className="skeleton-image mb-2"></div>
                      <div className="skeleton-text skeleton-subtitle mb-1"></div>
                      <div className="skeleton-text skeleton-price"></div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          </div>
          
          <div className="col-lg-4">
            <div className="card skeleton-card">
              <div className="card-header">
                <div className="skeleton-text skeleton-subtitle"></div>
              </div>
              <div className="card-body">
                {Array.from({ length: 5 }).map((_, index) => (
                  <div key={index} className="d-flex align-items-center mb-3">
                    <div className="skeleton-image" style={{ width: '50px', height: '50px', marginRight: '15px' }}></div>
                    <div className="flex-grow-1">
                      <div className="skeleton-text skeleton-subtitle mb-1"></div>
                      <div className="skeleton-text" style={{ width: '60%' }}></div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default DashboardSkeleton;
import React, { useEffect } from 'react';
import { useUserNotificationStore } from '../../store/userNotificationStore';

const Notifications: React.FC = () => {
  const { notifications, fetchNotifications, deleteNotification } = useUserNotificationStore();

  useEffect(() => {
    fetchNotifications();
  }, [fetchNotifications]);

  return (
    <div className="main-content">
      <div className="home1-about-section mb-120 mt-120">
        <div className="container">
          <div className="row">
            <div className="col-12">
              <div className="section-title text-center mb-5">
                <h2 className="display-5 mb-3">Notifications</h2>
                <p className="lead text-muted">Stay updated with your auction activities</p>
              </div>
            </div>
          </div>

          <div className="row justify-content-center">
            <div className="col-lg-8">
              {notifications.length === 0 ? (
                <div className="text-center py-5">
                  <i className="bi bi-bell" style={{ fontSize: '4rem', color: 'var(--primary-color)', opacity: 0.3 }}></i>
                  <h4 className="mb-3 text-dark">No notifications yet</h4>
                  <p className="text-muted">You'll see notifications here when you have new activity.</p>
                </div>
              ) : (
                <div className="settings-card">
                  <div className="d-flex justify-content-between align-items-center mb-4">
                    <h5 className="mb-0">All Notifications</h5>
                    <span className="badge bg-primary">{notifications.length}</span>
                  </div>
                  
                  <div className="list-group list-group-flush">
                    {notifications.map(notification => (
                      <div key={notification.id} className="list-group-item d-flex justify-content-between align-items-start">
                        <div className="flex-grow-1">
                          <p className="mb-1">{notification.message}</p>
                          <small className="text-muted">
                            {new Date(notification.createdAt).toLocaleString()}
                          </small>
                        </div>
                        <button 
                          className="btn btn-sm btn-outline-danger ms-3"
                          onClick={() => deleteNotification(notification.id)}
                          title="Delete notification"
                        >
                          <i className="bi bi-trash"></i>
                        </button>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Notifications;
import React, { useState, useEffect, useRef } from 'react';
import { Link } from 'react-router-dom';
import { useUserNotificationStore } from '../store/userNotificationStore';
import { APP_ROUTES } from '../config/constants';

const NotificationIcon: React.FC = () => {
  const { notifications, loading, fetchNotifications } = useUserNotificationStore();
  const unreadCount = notifications.length;
  const [isOpen, setIsOpen] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    fetchNotifications();
    
    const handleClickOutside = (event: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
        setIsOpen(false);
      }
    };

    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const recentNotifications = notifications?.slice(0, 3) || [];

  return (
    <div className="notification-wrapper" ref={dropdownRef}>
      <button 
        className="notification-icon-btn"
        onClick={() => setIsOpen(!isOpen)}
        aria-label={`Notifications (${unreadCount} unread)`}
      >
        <i className="bi bi-bell notification-bell"></i>
        {unreadCount > 0 && (
          <span className="notification-badge">{unreadCount > 99 ? '99+' : unreadCount}</span>
        )}
      </button>

      {isOpen && (
        <div className="notification-dropdown">
          <div className="notification-header">
            <h4>Notifications</h4>
            {unreadCount > 0 && (
              <span className="notification-count">{unreadCount} new</span>
            )}
          </div>
          
          <div className="notification-list">
            {loading ? (
              <div className="notification-loading">Loading...</div>
            ) : recentNotifications.length === 0 ? (
              <div className="no-notifications">No new notifications</div>
            ) : (
              recentNotifications.map(notification => (
                <Link
                  key={notification.id}
                  to={APP_ROUTES.NOTIFICATIONS}
                  className="notification-item"
                  onClick={() => setIsOpen(false)}
                >
                  <p className="notification-message">{notification.message}</p>
                  <small className="notification-time">
                    {new Date(notification.createdAt).toLocaleString()}
                  </small>
                </Link>
              ))
            )}
          </div>
          
          {notifications.length > 0 && (
            <div className="notification-footer">
              <Link 
                to={APP_ROUTES.NOTIFICATIONS} 
                className="view-all-link"
                onClick={() => setIsOpen(false)}
              >
                View All Notifications
              </Link>
            </div>
          )}
        </div>
      )}
    </div>
  );
};

export default NotificationIcon;
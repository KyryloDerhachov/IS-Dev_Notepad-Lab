import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useEffect, useState } from 'react';
import { profileApi } from '../services/api';
import '../styles/dashboard.css';

const Dashboard = () => {
  const navigate = useNavigate();
  const { logout } = useAuth();
  const [user, setUser] = useState(null);

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  const goToEditProfile = () => {
    navigate('/profile/edit');
  };

  useEffect(() => {
    const loadData = async () => {
      const result = await profileApi.getProfile();
      if (result.success) {
        setUser(result.data.data);
      }
    };
    loadData();
  }, []);

  return (
    <div className="dashboard">
      <div className="dashboard-header">
        <div className="dashboard-avatar">
          {user?.photoUrl ? (
            <img
              src={profileApi.BACKEND_URL+user.photoUrl}
              onClick={() => navigate('/profile')}
              alt="Avatar"
            />
          ) : (
            <div className="no-avatar">No photo</div>
          )}
        </div>
        <div className="dashboard-username">
          <h3>{user?.nickName || 'User'}</h3>
        </div>
        <div className="dashboard-actions-top">
          <button className="btn secondary" onClick={goToEditProfile}>
            Edit profile
          </button>
          <button className="btn logout-btn" onClick={handleLogout}>
            Log out
          </button>
        </div>
      </div>
      <div className="dashboard-bottom-text">
        <h2>Welcome!</h2>
        <p>You have successfully logged in.</p>
      </div>
    </div>
  );
};

export default Dashboard;

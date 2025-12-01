import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Dashboard = () => {
  const navigate = useNavigate();
  const { logout } = useAuth();

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <div className="dashboard">
      <h2>Welcome!</h2>
      <p>You are logged in.</p>
      <button className="btn logout-btn" onClick={handleLogout}>
        Log out
      </button>
    </div>
  );
};

export default Dashboard;
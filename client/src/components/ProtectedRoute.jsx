import React from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const ProtectedRoute = ({children, requireAdmin = false}) => {
  const { isAuthenticated, hasAccess, isAdmin, loading } = useAuth();

  if (loading) {
    return <div>loading...</div>;
  }
  if (requireAdmin && !isAdmin) {
    return <div className="error">Access denied. Administrator rights required.</div>;
  }
  return isAuthenticated ? children : <Navigate to="/" replace />;
};

export default ProtectedRoute;
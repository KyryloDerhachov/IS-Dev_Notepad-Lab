import React, { createContext, useContext, useState, useEffect } from 'react';
import { authApi } from '../services/api';
import { jwtDecode } from 'jwt-decode';

const AuthContext = createContext();

export const useAuth = () => useContext(AuthContext);

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const isAuthenticated = !!user;
  const isAdmin = user?.role?.toLowerCase() === 'admin';
  const hasAccess = user?.hasAccess ?? false;

  useEffect(() => {
    const token = localStorage.getItem('access_token');
    if (token) {
      try {
        const decoded = jwtDecode(token);
        setUser({
          token,
          id: decoded.nameid || decoded['nameidentifier'],
          username: decoded.unique_name || decoded.name,
          role: decoded.role || decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
          hasAccess: decoded.has_access === 'True' || decoded.has_access === true,
        });
      } catch (e) {
        console.error('Invalid token', e);
        localStorage.removeItem('access_token');
      }
    }
    setLoading(false);
  }, []);

  const login = async (username, password) => {
    const result = await authApi.login(username, password);
    if (result.success) {
      const { token } = result.data;
      localStorage.setItem('access_token', token);

      try {
        const decoded = jwtDecode(token);
        setUser({
          token,
          id: decoded.nameid || decoded['nameidentifier'],
          username: decoded.unique_name || decoded.name,
          role: decoded.role || decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
          hasAccess: decoded.has_access === 'True' || decoded.has_access === true,
        });
      } catch (e) {
        console.error('Failed to decode token after login', e);
        setUser({ token });
      }

      return { success: true };
    }
    return result;
  };

  const logout = () => {
    localStorage.removeItem('access_token');
    setUser(null);
  };


  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated,
        isAdmin,
        hasAccess,
        login,
        logout,
        loading,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};
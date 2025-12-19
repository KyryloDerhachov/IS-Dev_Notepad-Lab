import axios from 'axios';


const api = axios.create({
  baseURL: 'http://localhost:5275/api',
  headers: { 'Content-Type': 'application/json' },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('access_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const authApi = {
  login: async (username, password) => {
    try {
      const response = await api.post('/auth/login', { username, password });
      return { success: true, data: response.data };
    } catch (err) {
      console.error('Login error:', err.response?.data);
      return {
        success: false,
        error: err.response?.data?.errorMessage,
      };
    }
  },
};
export const profileApi = {
  BACKEND_URL : 'http://localhost:5275',
  getProfile: async () => {
    try {
      const res = await api.get('/profile');
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.message || `Error ${err.response?.status}`
      };
    }
  },
  updateProfile: async (formData) => {
    try {
      const res = await api.put('/profile', formData);
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.errorMessage || err.response?.data?.message || 'Ошибка сервера'
      };
    }
  },
  uploadPhoto: async (formData) => {
    try {
      const res = await api.post('/profile/photo', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.message || 'Photo upload error',
      };
    }
  },
};
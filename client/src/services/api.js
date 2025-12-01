import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5275/api',  
  headers: { 'Content-Type': 'application/json' },
  withCredentials: false,                 
});

export const authApi = {
  login: async (username, password) => {
    try {
      const response = await api.post('/auth/login', { username, password });
      return { success: true, data: response.data };
    } catch (err) {
      console.error('API error:', err.response?.data);
      return {
        success: false,
        error: err.response?.data?.errorMessage || 'The server is not responding.'
      };
    }
  },
};
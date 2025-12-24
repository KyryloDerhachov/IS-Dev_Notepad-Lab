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

export const notesApi = {
  getNotes: async (titleFilter = '', dateFrom = '') => {
    const params = new URLSearchParams();
    if (titleFilter) params.append('titleFilter', titleFilter);
    if (dateFrom) params.append('dateFrom', dateFrom);

    const response = await api.get(`/notes?${params.toString()}`);
    return response.data;
  },

  getNote: async (id) => {
    const response = await api.get(`/notes/${id}`);
    return response.data;
  },

  createNote: async (data) => {
    const response = await api.post('/notes', data);
    return response.data;
  },

  updateNote: async (id, data) => {
    const response = await api.put(`/notes/${id}`, data);
    return response.data;
  },

  deleteNote: async (id) => {
    const response = await api.delete(`/notes/${id}`);
    return response.data;
  },
};

export const adminApi = {
  getAllUsers: async () => {
    try {
      const res = await api.get('/admin/users');
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.message || 'Failed to load users',
      };
    }
  },

  setUserRole: async (userId, role) => {
    try {
      const res = await api.put(`/admin/users/${userId}/role`, `"${role}"`, {
        headers: { 'Content-Type': 'application/json' },
      });
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.message || 'Failed to update role',
      };
    }
  },

  setUserAccess: async (userId, grant) => {
    try {
      const res = await api.put(`/admin/users/${userId}/access`, grant);
      return { success: true, data: res.data };
    } catch (err) {
      return {
        success: false,
        error: err.response?.data?.message || 'Failed to update access',
      };
    }
  },

  getUsers: async () => {
    const res = await api.get('/admin/users');
    return res.data;
  },

  createUser: async (data) => {
    const res = await api.post('/admin/users', data);
    return res.data;
  },

  updateUser: async (id, data) => {
    const res = await api.put(`/admin/users/${id}`, data);
    return res.data;
  },

  deleteUser: async (id) => {
    const res = await api.delete(`/admin/users/${id}`);
    return res.data;
  },

  setUserRole: async (userId, role) => {
    const res = await api.put(
      `/admin/users/${userId}/role`,
      JSON.stringify(role),
      { headers: { 'Content-Type': 'application/json' } }
    );
    return res.data;
  },

  setUserAccess: async (userId, isActive) => {
    const res = await api.put(
      `/admin/users/${userId}/access`,
      isActive
    );
    return res.data;
  }
};
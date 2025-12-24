import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { adminApi } from '../services/api';
import { useAuth } from '../context/AuthContext';
import '../styles/adminPanel.css';

const AdminPage = () => {
  const navigate = useNavigate();
  const { logout } = useAuth();

  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [modalOpen, setModalOpen] = useState(false);
  const [editingUser, setEditingUser] = useState(null);

  useEffect(() => {
    loadUsers();
  }, []);

  const loadUsers = async () => {
    setLoading(true);
    setError('');

    try {
      const result = await adminApi.getUsers();
      setUsers(result);
    } catch (err) {
      if (err.response?.status === 401 || err.response?.status === 403) {
        setError('Access denied. Admin role required.');
        navigate('/dashboard');
      } else {
        setError('Network error');
      }
    } finally {
      setLoading(false);
    }
  };

  const openCreateModal = () => {
    setEditingUser({
      username: '',
      password: '',
      nickName: '',
      firstName: '',
      lastName: '',
      dateOfBirth: '',
      sex: 0,
      status: 0,
      role: 'regularUser',
      isActive: true
    });
    setModalOpen(true);
  };

  const openEditModal = (user) => {
    setEditingUser({
      id: user.id,
      username: user.username,
      nickName: user.nickName ?? '',
      firstName: user.firstName ?? '',
      lastName: user.lastName ?? '',
      dateOfBirth: user.dateOfBirth
        ? user.dateOfBirth.slice(0, 10)
        : '',
      sex: user.sex ?? 0,
      status: user.status ?? 0,
      role: user.role ?? 'regularUser',
      isActive: user.isActive
    });
    setModalOpen(true);
  };

  const handleUserSubmit = async (e) => {
    e.preventDefault();
    setError('');

    try {
      if (editingUser.id) {
        await adminApi.updateUser(editingUser.id, editingUser);
      } else {
        await adminApi.createUser(editingUser);
      }

      await loadUsers();
      setModalOpen(false);
      setEditingUser(null);
    } catch (err) {
      setError(err.response?.data?.message || 'Error saving user');
    }
  };

  const handleDeleteUser = async (userId) => {
    if (!window.confirm('Delete user permanently?')) return;

    try {
      await adminApi.deleteUser(userId);
      setUsers(prev => prev.filter(u => u.id !== userId));
    } catch (err) {
      setError(err.response?.data?.message || 'Error deleting user');
    }
  };

  const toggleLock = async (userId, isActive) => {
    try {
      await adminApi.setUserAccess(userId, !isActive);

      setUsers(prev =>
        prev.map(u =>
          u.id === userId ? { ...u, isActive: !isActive } : u
        )
      );
    } catch {
      setError('Error changing user status');
    }
  };

  const changeRole = async (userId, role) => {
    try {
      await adminApi.setUserRole(userId, role);

      setUsers(prev =>
        prev.map(u =>
          u.id === userId ? { ...u, role } : u
        )
      );
    } catch {
      setError('Error updating role');
    }
  };

  if (loading) return <div>Loading users...</div>;

  return (
    <div className="admin-page container">
      <h2>Admin Panel - User Management</h2>

      {error && <div className="error">{error}</div>}

      <div className="admin-actions">
        <button className="btn secondary" onClick={() => {navigate('/'); logout()}}>
          Logout
        </button>
        <button className="btn primary" onClick={openCreateModal}>
          Create New User
        </button>
      </div>

      <table className="admin-users-table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Username</th>
            <th>Nickname</th>
            <th>First Name</th>
            <th>Last Name</th>
            <th>Status</th>
            <th>Date of Birsd</th>
            <th>Role</th>
            <th>Active</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {users.length === 0 ? (
            <tr>
              <td colSpan="9" className="empty">No users found</td>
            </tr>
          ) : (
            users.map(user => (
              <tr key={user.id}>
                <td>{user.id}</td>
                <td>{user.username}</td>
                <td>{user.nickName || '-'}</td>
                <td>{user.firstName}</td>
                <td>{user.lastName}</td>
                <td>{user.status === 0 ? 'Student' : 'Teacher'}</td>
                <td>{user.dateOfBirth}</td>
                <td>
                  <select
                    value={user.role ?? 'regularUser'}
                    onChange={(e) => {
                      if (e.target.value !== user.role) {
                        changeRole(user.id, e.target.value);
                      }
                    }}
                  >
                    <option value="regularUser">regularUser</option>
                    <option value="admin">admin</option>
                  </select>
                </td>
                <td>{user.isActive ? 'Active' : 'Blocked'}</td>
                <td className="actions">
                  <button
                    className="btn small"
                    onClick={() => openEditModal(user)}
                  >
                    Edit
                  </button>
                  <button
                    className={`btn small ${user.isActive ? 'danger' : 'success'}`}
                    onClick={() => toggleLock(user.id, user.isActive)}
                  >
                    {user.isActive ? 'Block' : 'Unblock'}
                  </button>
                  <button
                    className="btn small danger"
                    onClick={() => handleDeleteUser(user.id)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>

      {modalOpen && editingUser && (
        <div className="modal-overlay" onClick={() => setModalOpen(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h3>{editingUser.id ? 'Edit User' : 'Create New User'}</h3>

            <form onSubmit={handleUserSubmit}>
              <div className="form-group">
                <label>Username *</label>
                <input
                  type="text"
                  value={editingUser.username}
                  onChange={(e) =>
                    setEditingUser({ ...editingUser, username: e.target.value })
                  }
                  required
                />
              </div>

              {!editingUser.id && (
                <div className="form-group">
                  <label>Password *</label>
                  <input
                    type="password"
                    value={editingUser.password || ''}
                    onChange={(e) =>
                      setEditingUser({ ...editingUser, password: e.target.value })
                    }
                    required
                  />
                </div>
              )}

              <div className="form-group">
                <label>Nickname</label>
                <input
                  type="text"
                  value={editingUser.nickName}
                  onChange={(e) =>
                    setEditingUser({ ...editingUser, nickName: e.target.value })
                  }
                />
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>First Name</label>
                  <input
                    type="text"
                    value={editingUser.firstName}
                    onChange={(e) =>
                      setEditingUser({ ...editingUser, firstName: e.target.value })
                    }
                  />
                </div>
                <div className="form-group">
                  <label>Last Name</label>
                  <input
                    type="text"
                    value={editingUser.lastName}
                    onChange={(e) =>
                      setEditingUser({ ...editingUser, lastName: e.target.value })
                    }
                  />
                </div>
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>Sex</label>
                  <select
                    value={editingUser.sex}
                    onChange={(e) =>
                      setEditingUser({
                        ...editingUser,
                        sex: Number(e.target.value)
                      })
                    }
                  >
                    <option value={0}>Male</option>
                    <option value={1}>Female</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Status</label>
                  <select
                    value={editingUser.status}
                    onChange={(e) =>
                      setEditingUser({
                        ...editingUser,
                        status: Number(e.target.value)
                      })
                    }
                  >
                    <option value={0}>Student</option>
                    <option value={1}>Teacher</option>
                  </select>
                </div>
              </div>
              <div className="form-group">
                <label>Date of Birth *</label>
                <input
                  type="date"
                  value={editingUser.dateOfBirth}
                  onChange={(e) =>
                    setEditingUser({
                      ...editingUser,
                      dateOfBirth: e.target.value
                    })
                  }
                  required
                />
              </div>
              <div className="modal-actions">
                <button type="submit" className="btn primary">
                  Save
                </button>
                <button
                  type="button"
                  className="btn secondary"
                  onClick={() => setModalOpen(false)}
                >
                  Cancel
                </button>
              </div>
            </form>

          </div>
        </div>
      )}
    </div>
  );
};

export default AdminPage;

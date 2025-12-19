import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { profileApi } from '../services/api';
import '../styles/profileEdit.css';

const ProfilePage = () => {
  const navigate = useNavigate();
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const loadProfile = async () => {
      const result = await profileApi.getProfile();
      if (result.success) {
        setProfile(result.data.data);
      } else {
        setError('Unable to load profile');
      }
      setLoading(false);
    };
    loadProfile();
  }, []);

  if (loading) {
    return <div className="loading">Profile upload...</div>;
  }

  if (error) {
    return <div className="error">{error}</div>;
  }

  const formatDate = (dateString) => {
    if (!dateString) return '—';
    return new Date(dateString).toLocaleDateString('uk-UA', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
    });
  };

  const getSexLabel = (sex) => {
    switch (sex) {
      case 0: return 'Male';
      case 1: return 'Female';
      default: return 'Not specified';
    }
  };

  const getStatusLabel = (status) => {
    switch (status) {
      case 0: return 'Student';
      case 1: return 'Lecturer';
      default: return '—';
    }
  };

  return (
    <div className="profile-edit container">
      <h2>My profile</h2>

      <div className="avatar-section" style={{ marginBottom: '30px' }}>
        {profile?.photoUrl ? (
          <img
            src={profileApi.BACKEND_URL+profile.photoUrl}
            alt="Фото профілю"
            className="avatar-preview"
            style={{ maxWidth: '250px', borderRadius: '12px' }}
          />
        ) : (
          <div className="no-photo" style={{ width: '250px', height: '250px', fontSize: '1.5em' }}>
            No photo
          </div>
        )}
      </div>

      <div className="form-grid" style={{ marginBottom: '40px' }}>
        <div className="form-group">
          <label>Nickname</label>
          <div className="profile-view-value">
            {profile?.nickName || <em>Not specified</em>}
          </div>
        </div>

        <div className="form-group">
          <label>First Name</label>
          <div className="profile-view-value">
            {profile?.firstName || <em>Not specified</em>}
          </div>
        </div>

        <div className="form-group">
          <label>Last name</label>
          <div className="profile-view-value">
            {profile?.lastName || <em>Not specified</em>}
          </div>
        </div>

        <div className="form-group">
          <label>Date of birth</label>
          <div className="profile-view-value">
            {formatDate(profile?.dateOfBirth)}
          </div>
        </div>

        <div className="form-group">
          <label>Sex</label>
          <div className="profile-view-value">
            {getSexLabel(profile?.sex)}
          </div>
        </div>

        <div className="form-group">
          <label>Status</label>
          <div className="profile-view-value">
            {getStatusLabel(profile?.status)}
          </div>
        </div>
      </div>

      <div className="form-actions">
        <button
          type="button"
          className="btn"
          onClick={() => navigate('/profile/edit')}
        >
          Edit profile
        </button>
        <button
          type="button"
          className="btn secondary"
          onClick={() => navigate('/dashboard')}
        >
          Home
        </button>
      </div>
    </div>
  );
};

export default ProfilePage;
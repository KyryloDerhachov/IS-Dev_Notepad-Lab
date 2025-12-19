import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { profileApi } from '../services/api';
import '../styles/profileEdit.css';

const BACKEND_URL = 'http://localhost:5275';

const ProfileEdit = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [success, setSuccess] = useState('');

  const [formData, setFormData] = useState({
    nickName: '',
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    sex: 0,
    status: 0,
    photo: null,
  });

  const [photoPreview, setPhotoPreview] = useState(null);

  const [errors, setErrors] = useState({
    nickName: '',
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    photo: '',
    general: '',
  });

  useEffect(() => {
    const loadProfile = async () => {
      try {
        const result = await profileApi.getProfile();
        if (result.success) {
          const user = result.data.data;

          setFormData({
            nickName: user.nickName || '',
            firstName: user.firstName || '',
            lastName: user.lastName || '',
            dateOfBirth: user.dateOfBirth || '',
            sex: user.sex ?? 0,
            status: user.status ?? 0,
            photo: null,
          });

          if (user.photoUrl) {
            setPhotoPreview(`${BACKEND_URL}${user.photoUrl}`);
          }
        }
      } catch (err) {
        setErrors((prev) => ({ ...prev, general: 'Failed to load profile' }));
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    loadProfile();
  }, []);

  const validateField = (name, value) => {
    let error = '';

    switch (name) {
      case 'nickName':
        if (!value.trim()) {
          error = 'Nickname is required';
        } else if (value.trim().length < 3) {
          error = 'Minimum 3 characters';
        } else if (!/^[a-zA-Z0-9]+$/.test(value.trim())) {
          error = 'Only letters and numbers allowed';
        }
        break;

      case 'firstName':
        if (value.trim() && value.trim().length < 2) {
          error = 'Minimum 2 characters';
        } else if (!/^[a-zA-Z0-9]+$/.test(value.trim())) {
          error = 'Only letters and numbers allowed';
        }
        break;

      case 'lastName':
        if (value.trim() && value.trim().length < 2) {
          error = 'Minimum 2 characters';
        } else if (!/^[a-zA-Z0-9]+$/.test(value.trim())) {
          error = 'Only letters and numbers allowed';
        }
        break;

      case 'dateOfBirth':
        if (value) {
          const birthDate = new Date(value);
          const today = new Date();
          const minDate = new Date();
          minDate.setFullYear(today.getFullYear() - 10);

          if (birthDate > today) {
            error = 'Date cannot be in the future';
          } else if (birthDate > minDate) {
            error = 'You must be at least 10 years old';
          }
        }
        break;

      default:
        break;
    }

    return error;
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));

    const error = validateField(name, value);
    setErrors((prev) => ({ ...prev, [name]: error, general: '' }));
  };

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    setErrors((prev) => ({ ...prev, photo: '', general: '' }));

    if (!file) {
      setFormData((prev) => ({ ...prev, photo: null }));
      setPhotoPreview(null);
      return;
    }

    if (!file.type.startsWith('image/')) {
      setErrors((prev) => ({ ...prev, photo: 'Only image files are allowed' }));
      e.target.value = '';
      return;
    }
    if (file.size > 1 * 1024 * 1024) {
      setErrors((prev) => ({ ...prev, photo: 'Maximum size: 1 MB' }));
      e.target.value = '';
      return;
    }

    setFormData((prev) => ({ ...prev, photo: file }));
    setPhotoPreview(URL.createObjectURL(file));
  };

  const validateAll = () => {
    const newErrors = {};

    newErrors.nickName = validateField('nickName', formData.nickName);
    newErrors.firstName = validateField('firstName', formData.firstName);
    newErrors.lastName = validateField('lastName', formData.lastName);
    newErrors.dateOfBirth = validateField('dateOfBirth', formData.dateOfBirth);

    setErrors((prev) => ({ ...prev, ...newErrors }));

    return !Object.values(newErrors).some((err) => err !== '');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSuccess('');
    setErrors((prev) => ({ ...prev, general: '' }));

    if (!validateAll()) {
      return;
    }

    setSaving(true);

    const payload = {
      NickName: formData.nickName.trim(),
      FirstName: formData.firstName.trim() || null,
      LastName: formData.lastName.trim() || null,
      DateOfBirth: formData.dateOfBirth || null,
      Sex: formData.sex,
      Status: formData.status,
    };

    try {
      const profileResult = await profileApi.updateProfile(payload);
      if (!profileResult.success) {
        setErrors((prev) => ({ ...prev, general: profileResult.error || 'Failed to save profile' }));
        return;
      }

      if (formData.photo) {
        const photoFormData = new FormData();
        photoFormData.append('file', formData.photo);

        const photoResult = await profileApi.uploadPhoto(photoFormData);
        if (!photoResult.success) {
          setErrors((prev) => ({ ...prev, general: photoResult.error || 'Failed to upload photo' }));
          return;
        }

        if (photoResult.data?.photoUrl) {
          setPhotoPreview(`${BACKEND_URL}${photoResult.data.photoUrl}`);
        }
      }

      setSuccess('Profile successfully updated!');
      setFormData((prev) => ({ ...prev, photo: null }));
    } catch (err) {
      setErrors((prev) => ({ ...prev, general: 'Unexpected error occurred' }));
      console.error(err);
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <div className="loading">Loading profile...</div>;
  }

  const hasFieldErrors = Object.values(errors).some((err) => err !== '' && err !== errors.general);

  return (
    <div className="profile-edit container">
      <h2>Edit Profile</h2>

      {success && <div className="success">{success}</div>}
      {errors.general && <div className="error general">{errors.general}</div>}

      <form onSubmit={handleSubmit} className="profile-form">
        <div className="avatar-section">
          {photoPreview ? (
            <img src={photoPreview} alt="Profile photo" className="avatar-preview" />
          ) : (
            <div className="no-photo">No photo</div>
          )}

          <input
            type="file"
            accept="image/*" 
            onChange={handleFileChange}
            id="photo-upload"
            style={{ display: 'none' }}
          />
          <label htmlFor="photo-upload" className="btn secondary">
            {photoPreview ? 'Change photo' : 'Upload photo'}
          </label>

          {errors.photo && <div className="field-error">{errors.photo}</div>}
        </div>

        <div className="form-grid">
          <div className="form-group">
            <label>
              Nickname<span className="required">*</span>
            </label>
            <input
              type="text"
              name="nickName"
              value={formData.nickName}
              onChange={handleChange}
              className={errors.nickName ? 'error' : ''}
              placeholder="Required"
            />
            {errors.nickName && <div className="field-error">{errors.nickName}</div>}
          </div>

          <div className="form-group">
            <label>First Name</label>
            <input
              type="text"
              name="firstName"
              value={formData.firstName}
              onChange={handleChange}
              className={errors.firstName ? 'error' : ''}
            />
            {errors.firstName && <div className="field-error">{errors.firstName}</div>}
          </div>

          <div className="form-group">
            <label>Last Name</label>
            <input
              type="text"
              name="lastName"
              value={formData.lastName}
              onChange={handleChange}
              className={errors.lastName ? 'error' : ''}
            />
            {errors.lastName && <div className="field-error">{errors.lastName}</div>}
          </div>

          <div className="form-group">
            <label>Date of Birth</label>
            <input
              type="date"
              name="dateOfBirth"
              value={formData.dateOfBirth}
              onChange={handleChange}
              className={errors.dateOfBirth ? 'error' : ''}
            />
            {errors.dateOfBirth && <div className="field-error">{errors.dateOfBirth}</div>}
          </div>

          <div className="form-group">
            <label>Sex</label>
            <select
              value={formData.sex}
              onChange={(e) => setFormData((prev) => ({ ...prev, sex: Number(e.target.value) }))}
            >
              <option value={0}>Male</option>
              <option value={1}>Female</option>
            </select>
          </div>

          <div className="form-group">
            <label>Status</label>
            <select
              value={formData.status}
              onChange={(e) => setFormData((prev) => ({ ...prev, status: Number(e.target.value) }))}
            >
              <option value={0}>Student</option>
              <option value={1}>Teacher</option>
            </select>
          </div>
        </div>

        <div className="form-actions">
          <button
            type="submit"
            className="btn"
            disabled={saving || hasFieldErrors || !formData.nickName.trim()}
          >
            {saving ? 'Saving...' : 'Save Changes'}
          </button>
          <button
            type="button"
            className="btn secondary"
            onClick={() => navigate('/dashboard')}
            disabled={saving}
          >
            Cancel
          </button>
        </div>
      </form>
    </div>
  );
};

export default ProfileEdit;
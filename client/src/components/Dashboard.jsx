import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useEffect, useState } from 'react';
import { profileApi, notesApi } from '../services/api';
import '../styles/dashboard.css';

const Dashboard = () => {
  const navigate = useNavigate();
  const { logout, userAuth, isAdmin } = useAuth();

  const [user, setUser] = useState(null);
  const [notes, setNotes] = useState([]);
  const [filteredNotes, setFilteredNotes] = useState([]);
  const [selectedNote, setSelectedNote] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');


  const [titleFilter, setTitleFilter] = useState('');
  const [dateFilter, setDateFilter] = useState('');

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  const goToEditProfile = () => {
    navigate('/profile/edit');
  };


  useEffect(() => {
    const loadProfile = async () => {
      const result = await profileApi.getProfile();
      if (result.success) {
        setUser(result.data.data);
      }
    };
    loadProfile();
      if (isAdmin) {
        navigate('/admin');
      }
  }, []);


  useEffect(() => {
    const loadAllNotes = async () => {
      setLoading(true);
      setError('');
      try {
        const result = await notesApi.getNotes();
        if (result.success) {
          const sortedNotes = result.data.sort(
            (a, b) => new Date(b.createdAt) - new Date(a.createdAt)
          );
          setNotes(sortedNotes);
          setFilteredNotes(sortedNotes);
        } else {
          setError('Unable to load notes');
        }
      } catch (err) {
        setError('Network error while loading notes');
      } finally {
        setLoading(false);
      }
    };

    loadAllNotes();
  }, []);


  useEffect(() => {
    let filtered = notes;

    if (titleFilter.trim()) {
      filtered = filtered.filter(note =>
        note.title.toLowerCase().includes(titleFilter.toLowerCase().trim())
      );
    }

    if (dateFilter) {
      filtered = filtered.filter(note =>
        new Date(note.createdAt).toDateString() === new Date(dateFilter).toDateString()
      );
    }

    setFilteredNotes(filtered);
  }, [notes, titleFilter, dateFilter]);

  const selectNote = (note) => {
    setSelectedNote({ ...note });
  };

  const createNewNote = () => {
    setSelectedNote({
      id: null,
      title: '',
      content: '',
      createdAt: new Date().toISOString(),
      updatedAt: null
    });
  };

  const handleSave = async () => {
    if (!selectedNote?.title?.trim()) {
      setError('Note title is required');
      return;
    }

    setSaving(true);
    setError('');

    try {
      if (selectedNote.id) {
        const result = await notesApi.updateNote(selectedNote.id, {
          title: selectedNote.title.trim(),
          content: selectedNote.content || ''
        });
        if (result.success) {
          await refreshNotes();
          setSelectedNote(null);
        }
      } else {
        const result = await notesApi.createNote({
          title: selectedNote.title.trim(),
          content: selectedNote.content || ''
        });
        if (result.success) {
          await refreshNotes();
          setSelectedNote(null);
        }
      }
    } catch (err) {
      setError('Error saving note');
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async () => {
    if (!selectedNote?.id || !window.confirm('Delete note permanently?')) return;

    try {
      const result = await notesApi.deleteNote(selectedNote.id);
      if (result.success) {
        await refreshNotes();
        setSelectedNote(null);
      }
    } catch (err) {
      setError('Error deleting note');
    }
  };

  const refreshNotes = async () => {
    const result = await notesApi.getNotes();
    if (result.success) {
      const sorted = result.data.sort(
        (a, b) => new Date(b.createdAt) - new Date(a.createdAt)
      );
      setNotes(sorted);
    }
  };

  return (
    <div className="dashboard">
      <div className="dashboard-header">
        <div className="dashboard-avatar">
          {user?.photoUrl ? (
            <img
              src={profileApi.BACKEND_URL + user.photoUrl}
              onClick={() => navigate('/profile')}
              alt="Avatar"
              style={{ cursor: 'pointer', borderRadius: '50%' }}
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
      <div className="dashboard-notes-full">
        <div className="notes-header">
          <h2>My Notes</h2>
          <button className="btn primary" onClick={createNewNote}>
            + New Note
          </button>
        </div>
        <div className="notes-filters">
          <input
            type="text"
            placeholder="Filter by title"
            value={titleFilter}
            onChange={(e) => setTitleFilter(e.target.value)}
          />
          <input
            type="date"
            value={dateFilter}
            onChange={(e) => setDateFilter(e.target.value)}
          />
          <button
            className="btn secondary"
            onClick={() => {
              setTitleFilter('');
              setDateFilter('');
            }}
          >
            Clear filters
          </button>
        </div>

        {error && <div className="error">{error}</div>}

        {loading ? (
          <p>Loading notes...</p>
        ) : filteredNotes.length === 0 ? (
          <p className="empty">
            {notes.length === 0
              ? "You don't have any notes yet. Create your first one!"
              : "No notes match the selected filters"}
          </p>
        ) : (
          <div className="master-detail full">
            <div className="notes-list full">
              <ul className="notes-full-list">
                {filteredNotes.map((note) => (
                  <li
                    key={note.id}
                    onClick={() => selectNote(note)}
                    className={selectedNote?.id === note.id ? 'selected' : ''}
                  >
                    <div className="note-title">{note.title || 'Untitled'}</div>
                    <div className="note-date">
                      {new Date(note.createdAt).toLocaleDateString('en-US')}
                    </div>
                  </li>
                ))}
              </ul>
            </div>
            <div className="note-detail full">
              {selectedNote ? (
                <>
                  <h3>{selectedNote.id ? 'Edit Note' : 'New Note'}</h3>
                  <input
                    type="text"
                    placeholder="Note title *"
                    value={selectedNote.title}
                    onChange={(e) =>
                      setSelectedNote({ ...selectedNote, title: e.target.value })
                    }
                  />
                  <textarea
                    rows="12"
                    placeholder="Note content"
                    value={selectedNote.content}
                    onChange={(e) =>
                      setSelectedNote({ ...selectedNote, content: e.target.value })
                    }
                  />
                  <div className="note-actions">
                    <button
                      className="btn primary"
                      onClick={handleSave}
                      disabled={saving}
                    >
                      {saving ? 'Saving...' : 'Save'}
                    </button>
                    {selectedNote.id && (
                      <button className="btn danger" onClick={handleDelete}>
                        Delete
                      </button>
                    )}
                    <button
                      className="btn secondary"
                      onClick={() => setSelectedNote(null)}
                    >
                      Cancel
                    </button>
                  </div>
                </>
              ) : (
                <p className="empty-detail">
                  Select a note from the list or create a new one
                </p>
              )}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default Dashboard;
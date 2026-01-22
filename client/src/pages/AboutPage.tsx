import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { aboutApi } from '../services/api';
import type { AboutInfoResponse } from '../types/api';
import axios from 'axios';

function AboutPage() {
  const [about, setAbout] = useState<AboutInfoResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');
  const [isEditing, setIsEditing] = useState(false);
  const [editTitle, setEditTitle] = useState('');
  const [editContent, setEditContent] = useState('');
  const [isSaving, setIsSaving] = useState(false);
  const [success, setSuccess] = useState('');
  
  const { isAdmin } = useAuth();

  useEffect(() => {
    loadAbout();
  }, []);

  const loadAbout = async () => {
    try {
      setIsLoading(true);
      const data = await aboutApi.get();
      setAbout(data);
      setEditTitle(data.title);
      setEditContent(data.content);
    } catch (err) {
      if (axios.isAxiosError(err)) {
        setError(err.response?.data?.message || 'Failed to load About information');
      } else {
        setError('An unexpected error occurred');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const handleSave = async () => {
    setError('');
    setSuccess('');
    setIsSaving(true);

    try {
      const updated = await aboutApi.update({
        title: editTitle,
        content: editContent
      });
      setAbout(updated);
      setIsEditing(false);
      setSuccess('About information updated successfully!');
      setTimeout(() => setSuccess(''), 3000);
    } catch (err) {
      if (axios.isAxiosError(err)) {
        setError(err.response?.data?.message || 'Failed to update About information');
      } else {
        setError('An unexpected error occurred');
      }
    } finally {
      setIsSaving(false);
    }
  };

  const handleCancel = () => {
    setIsEditing(false);
    if (about) {
      setEditTitle(about.title);
      setEditContent(about.content);
    }
    setError('');
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (isLoading) {
    return <div className="loading">Loading About information...</div>;
  }

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
        <h1 className="page-title" style={{ margin: 0 }}>About</h1>
        
        {isAdmin && !isEditing && (
          <button 
            onClick={() => setIsEditing(true)}
            className="btn btn-primary"
          >
            ✏️ Edit
          </button>
        )}
      </div>

      {error && <div className="error-message">{error}</div>}
      {success && <div className="success-message">{success}</div>}

      {isEditing ? (
        <div className="card">
          <div className="form-group">
            <label htmlFor="title">Title</label>
            <input
              type="text"
              id="title"
              value={editTitle}
              onChange={(e) => setEditTitle(e.target.value)}
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="content">Content</label>
            <textarea
              id="content"
              value={editContent}
              onChange={(e) => setEditContent(e.target.value)}
              required
              rows={15}
              style={{ fontFamily: 'monospace' }}
            />
          </div>

          <div style={{ display: 'flex', gap: '10px' }}>
            <button 
              onClick={handleSave}
              className="btn btn-primary"
              disabled={isSaving}
            >
              {isSaving ? 'Saving...' : 'Save Changes'}
            </button>
            <button 
              onClick={handleCancel}
              className="btn btn-secondary"
              disabled={isSaving}
            >
              Cancel
            </button>
          </div>
        </div>
      ) : (
        <div className="card">
          {about ? (
            <>
              <h2>{about.title}</h2>
              
              <div style={{ whiteSpace: 'pre-wrap', lineHeight: '1.8' }}>
                {about.content}
              </div>
              
              <hr style={{ margin: '20px 0', border: 'none', borderTop: '1px solid #eee' }} />
              
              <p style={{ color: '#666', fontSize: '14px' }}>
                Last updated: {formatDate(about.lastUpdatedAt)}
              </p>
            </>
          ) : (
            <p>No About information available.</p>
          )}
        </div>
      )}
    </div>
  );
}

export default AboutPage;

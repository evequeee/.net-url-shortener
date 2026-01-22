import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { shortUrlsApi } from '../services/api';
import type { ShortUrlResponse } from '../types/api';
import axios from 'axios';

function UrlsTablePage() {
  const [urls, setUrls] = useState<ShortUrlResponse[]>([]);
  const [newUrl, setNewUrl] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  
  const { isAuthenticated, isAdmin, user } = useAuth();

  useEffect(() => {
    loadUrls();
  }, []);

  const loadUrls = async () => {
    try {
      setIsLoading(true);
      const data = await shortUrlsApi.getAll();
      setUrls(data);
    } catch (err) {
      setError('Failed to load URLs');
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setIsSubmitting(true);

    try {
      const created = await shortUrlsApi.create({ originalUrl: newUrl });
      setUrls([created, ...urls]);
      setNewUrl('');
      setSuccess('URL shortened successfully!');
      setTimeout(() => setSuccess(''), 3000);
    } catch (err) {
      if (axios.isAxiosError(err)) {
        setError(err.response?.data?.message || 'Failed to shorten URL');
      } else {
        setError('An unexpected error occurred');
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Are you sure you want to delete this URL?')) {
      return;
    }

    try {
      await shortUrlsApi.delete(id);
      setUrls(urls.filter(url => url.id !== id));
      setSuccess('URL deleted successfully!');
      setTimeout(() => setSuccess(''), 3000);
    } catch (err) {
      if (axios.isAxiosError(err)) {
        setError(err.response?.data?.message || 'Failed to delete URL');
      } else {
        setError('An unexpected error occurred');
      }
    }
  };

  const canDelete = (url: ShortUrlResponse) => {
    if (!isAuthenticated) return false;
    if (isAdmin) return true;
    const savedUser = localStorage.getItem('user');
    if (savedUser) {
      const userData = JSON.parse(savedUser);
      return url.createdBy === userData.username;
    }
    return false;
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (isLoading) {
    return <div className="loading">Loading URLs...</div>;
  }

  return (
    <div>
      <h1 className="page-title">Short URLs</h1>

      {isAuthenticated && (
        <div className="card" style={{ marginBottom: '20px' }}>
          <h3>Add New URL</h3>
          
          {error && <div className="error-message">{error}</div>}
          {success && <div className="success-message">{success}</div>}
          
          <form onSubmit={handleSubmit} style={{ display: 'flex', gap: '10px' }}>
            <input
              type="url"
              value={newUrl}
              onChange={(e) => setNewUrl(e.target.value)}
              placeholder="Enter URL to shorten (e.g., https://example.com)"
              required
              style={{ flex: 1, padding: '10px', borderRadius: '5px', border: '1px solid #ddd' }}
            />
            <button 
              type="submit" 
              className="btn btn-primary"
              disabled={isSubmitting}
            >
              {isSubmitting ? 'Shortening...' : 'Shorten'}
            </button>
          </form>
        </div>
      )}

      {!isAuthenticated && (
        <div className="card" style={{ marginBottom: '20px', backgroundColor: '#fff3cd' }}>
          <p>
            <strong>Note:</strong> You need to{' '}
            <Link to="/login">login</Link> to add new URLs or view URL details.
          </p>
        </div>
      )}

      {urls.length === 0 ? (
        <div className="card">
          <p>No URLs yet. Be the first to add one!</p>
        </div>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Short URL</th>
              <th>Original URL</th>
              <th>Created By</th>
              <th>Created At</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {urls.map((url) => (
              <tr key={url.id}>
                <td>
                  <code className="short-url">{url.code}</code>
                </td>
                <td style={{ maxWidth: '300px', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                  <a href={url.originalUrl} target="_blank" rel="noopener noreferrer">
                    {url.originalUrl}
                  </a>
                </td>
                <td>{url.createdBy}</td>
                <td>{formatDate(url.createdAt)}</td>
                <td>
                  {isAuthenticated && (
                    <Link 
                      to={`/urls/${url.id}`} 
                      className="btn btn-secondary"
                      style={{ marginRight: '5px', padding: '5px 10px', fontSize: '12px', fontWeight: '700', color: 'white' }}
                    >
                      View
                    </Link>
                  )}
                  
                  {canDelete(url) && (
                    <button
                      onClick={() => handleDelete(url.id)}
                      className="btn btn-danger"
                      style={{ padding: '5px 10px', fontSize: '12px' }}
                    >
                      Delete
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

export default UrlsTablePage;

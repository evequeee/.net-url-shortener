import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { shortUrlsApi } from '../services/api';
import type { ShortUrlDetailsResponse } from '../types/api';
import axios from 'axios';

function UrlInfoPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  
  const [url, setUrl] = useState<ShortUrlDetailsResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const loadUrl = async () => {
      if (!id) return;
      
      try {
        setIsLoading(true);
        const data = await shortUrlsApi.getById(parseInt(id));
        setUrl(data);
      } catch (err) {
        if (axios.isAxiosError(err)) {
          setError(err.response?.data?.message || 'Failed to load URL details');
        } else {
          setError('An unexpected error occurred');
        }
      } finally {
        setIsLoading(false);
      }
    };

    loadUrl();
  }, [id]);

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    });
  };

  const copyToClipboard = async () => {
    if (url) {
      try {
        await navigator.clipboard.writeText(url.shortUrl);
        alert('Short URL copied to clipboard!');
      } catch {
        alert('Failed to copy to clipboard');
      }
    }
  };

  if (isLoading) {
    return <div className="loading">Loading URL details...</div>;
  }

  if (error) {
    return (
      <div>
        <div className="error-message">{error}</div>
        <Link to="/" className="btn btn-secondary">
          Back to URLs
        </Link>
      </div>
    );
  }

  if (!url) {
    return (
      <div>
        <div className="error-message">URL not found</div>
        <Link to="/" className="btn btn-secondary">
          Back to URLs
        </Link>
      </div>
    );
  }

  return (
    <div>
      <button 
        onClick={() => navigate(-1)} 
        className="btn btn-secondary"
        style={{ marginBottom: '20px' }}
      >
        ← Back
      </button>

      <h1 className="page-title">URL Details</h1>

      <div className="card">
        <table style={{ width: '100%', borderCollapse: 'collapse' }}>
          <tbody>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', width: '150px', verticalAlign: 'top' }}>
                ID:
              </td>
              <td style={{ padding: '15px 0' }}>
                {url.id}
              </td>
            </tr>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', verticalAlign: 'top' }}>
                Short Code:
              </td>
              <td style={{ padding: '15px 0' }}>
                <code className="short-url" style={{ fontSize: '18px' }}>{url.code}</code>
              </td>
            </tr>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', verticalAlign: 'top' }}>
                Short URL:
              </td>
              <td style={{ padding: '15px 0' }}>
                <a 
                  href={url.shortUrl} 
                  target="_blank" 
                  rel="noopener noreferrer"
                  style={{ marginRight: '10px' }}
                >
                  {url.shortUrl}
                </a>
                <button 
                  onClick={copyToClipboard}
                  className="btn btn-secondary"
                  style={{ padding: '5px 10px', fontSize: '12px' }}
                >
                  Copy
                </button>
              </td>
            </tr>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', verticalAlign: 'top' }}>
                Original URL:
              </td>
              <td style={{ padding: '15px 0', wordBreak: 'break-all' }}>
                <a href={url.originalUrl} target="_blank" rel="noopener noreferrer">
                  {url.originalUrl}
                </a>
              </td>
            </tr>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', verticalAlign: 'top' }}>
                Created By:
              </td>
              <td style={{ padding: '15px 0' }}>
                👤 {url.createdBy}
              </td>
            </tr>
            <tr>
              <td style={{ padding: '15px 0', fontWeight: 'bold', verticalAlign: 'top' }}>
                Created At:
              </td>
              <td style={{ padding: '15px 0' }}>
                📅 {formatDate(url.createdAt)}
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div className="card" style={{ marginTop: '20px' }}>
        <h3>Test Redirect</h3>
        <p>Click the button below to test the redirect functionality:</p>
        <a 
          href={url.shortUrl} 
          target="_blank" 
          rel="noopener noreferrer"
          className="btn btn-primary"
        >
          Open Short URL →
        </a>
      </div>
    </div>
  );
}

export default UrlInfoPage;

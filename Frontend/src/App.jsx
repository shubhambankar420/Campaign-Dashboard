import React, { useState, useEffect } from 'react';
import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';
const API_KEY = 'Ad-Api-Key-123';

function App() {
  const [campaigns, setCampaigns] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [updatingCampaigns, setUpdatingCampaigns] = useState(new Set());

  useEffect(() => {
    fetchCampaigns();
  }, []);

  const fetchCampaigns = async () => {
    try {
      setLoading(true);
      const response = await axios.get(`${API_BASE_URL}/campaigns`);
      setCampaigns(response.data);
      setError(null);
    } catch (err) {
      setError('Failed to load campaigns.');
      console.error('Error fetching campaigns:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleStatusChange = async (campaignId, newStatus) => {

    const campaign = campaigns.find(c => c.id === campaignId);
    if (!campaign) return;

    const originalStatus = campaign.status;

    setUpdatingCampaigns(prev => new Set([...prev, campaignId]));


    setCampaigns(prevCampaigns =>
      prevCampaigns.map(c =>
        c.id === campaignId ? { ...c, status: newStatus } : c
      )
    );

    try {
 
      await axios.post(
        `${API_BASE_URL}/campaigns/${campaignId}/status`,
        { newStatus },
        {
          headers: {
            'X-API-KEY': API_KEY,
            'Content-Type': 'application/json'
          }
        }
      );

      setError(null);
    } catch (err) {

      setCampaigns(prevCampaigns =>
        prevCampaigns.map(c =>
          c.id === campaignId ? { ...c, status: originalStatus } : c
        )
      );

      const errorMessage = err.response?.data?.error 
        || err.response?.data?.Error
        || 'Failed to update campaign status. Please try again.';
      
      setError(`Error updating "${campaign.name}": ${errorMessage}`);
      console.error('Error updating campaign:', err);
    } finally {

      setUpdatingCampaigns(prev => {
        const newSet = new Set(prev);
        newSet.delete(campaignId);
        return newSet;
      });
    }
  };

  const getStatusBadgeClass = (status) => {
    switch (status.toLowerCase()) {
      case 'active':
        return 'status-badge status-active';
      case 'paused':
        return 'status-badge status-paused';
      case 'archived':
        return 'status-badge status-archived';
      default:
        return 'status-badge';
    }
  };

  const formatBudget = (budget) => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(budget);
  };

  if (loading) {
    return (
      <div className="app">
        <div className="header">
          <h1>Ad Campaign Status Dashboard</h1>
          <p>Real-time campaign management</p>
        </div>
        <div className="loading">Loading campaigns...</div>
      </div>
    );
  }

  return (
    <div className="app">
      <div className="header">
        <h1>Ad Campaign Status Dashboard</h1>
        <p>Real-time campaign management with optimistic UI updates</p>
      </div>

      {error && (
        <div className="error-banner">
          <span>{error}</span>
          <button onClick={() => setError(null)}>×</button>
        </div>
      )}

      <div className="table-container">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Campaign Name</th>
              <th>Status</th>
              <th>Budget</th>
              <th>Change Status</th>
            </tr>
          </thead>
          <tbody>
            {campaigns.length === 0 ? (
              <tr>
                <td colSpan="5" style={{ textAlign: 'center', padding: '40px' }}>
                  No campaigns found
                </td>
              </tr>
            ) : (
              campaigns.map(campaign => {
                const isUpdating = updatingCampaigns.has(campaign.id);
                return (
                  <tr key={campaign.id}>
                    <td>{campaign.id}</td>
                    <td>{campaign.name}</td>
                    <td>
                      <span className={
                        isUpdating 
                          ? 'status-badge status-updating' 
                          : getStatusBadgeClass(campaign.status)
                      }>
                        {isUpdating ? 'Updating...' : campaign.status}
                      </span>
                    </td>
                    <td className="budget">{formatBudget(campaign.budget)}</td>
                    <td>
                      <select
                        className="status-select"
                        value={campaign.status}
                        onChange={(e) => handleStatusChange(campaign.id, e.target.value)}
                        disabled={isUpdating}
                      >
                        <option value="Active">Active</option>
                        <option value="Paused">Paused</option>
                        <option value="Archived">Archived</option>
                      </select>
                    </td>
                  </tr>
                );
              })
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}

export default App;

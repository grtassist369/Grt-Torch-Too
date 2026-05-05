// frontend/grt-website/src/components/Dashboard/TrustScoreDisplay.tsx
// Component to display trust score

import React, { useEffect, useState } from 'react';
import { userService } from '../../services/userService';
import { TrustScore } from '../../types/user';

interface TrustScoreDisplayProps {
  userId: string;
}

export const TrustScoreDisplay: React.FC<TrustScoreDisplayProps> = ({ userId }) => {
  const [trustScore, setTrustScore] = useState<TrustScore | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadTrustScore = async () => {
      try {
        setLoading(true);
        const score = await userService.getTrustScore(userId);
        setTrustScore(score);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load trust score');
      } finally {
        setLoading(false);
      }
    };

    loadTrustScore();
  }, [userId]);

  const getBadgeColor = (badge: string): string => {
    const colors: { [key: string]: string } = {
      'Newcomer': '#gray',
      'Trusted': '#blue',
      'Highly Trusted': '#green',
      'Expert': '#gold',
    };
    return colors[badge] || '#gray';
  };

  if (loading) {
    return <div>Loading trust score...</div>;
  }

  if (error) {
    return <div className="error">Error: {error}</div>;
  }

  if (!trustScore) {
    return <div>No trust score available</div>;
  }

  return (
    <div className="trust-score-display">
      <h3>Trust Score</h3>
      <div className="trust-score-value" style={{ color: getBadgeColor(trustScore.badge) }}>
        <div className="score">{trustScore.score}</div>
        <div className="badge">{trustScore.badge}</div>
        <div className="percentile">Percentile: {trustScore.percentile}%</div>
      </div>
      <p className="last-updated">Last updated: {new Date(trustScore.lastUpdated).toLocaleDateString()}</p>
    </div>
  );
};

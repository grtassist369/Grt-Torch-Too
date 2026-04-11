// frontend/grt-website/src/components/Dashboard/TrustScoreDisplay.tsx
// Component to display trust score

import React, { useEffect, useState } from 'react';
import { TrustScore } from '../../types/user';

interface TrustScoreDisplayProps {
  userId: string;
  trustScore: TrustScore | null;
}

export const TrustScoreDisplay: React.FC<TrustScoreDisplayProps> = ({ userId, trustScore }) => {
  const getBadgeColor = (badge: string): string => {
    const colors: { [key: string]: string } = {
      'Newcomer': '#gray',
      'Trusted': '#blue',
      'Highly Trusted': '#green',
      'Expert': '#gold',
    };
    return colors[badge] || '#gray';
  };

  if (!trustScore) {
    return <div>Loading trust score...</div>;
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

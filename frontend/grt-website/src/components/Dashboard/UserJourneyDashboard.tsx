// frontend/grt-website/src/components/Dashboard/UserJourneyDashboard.tsx
// Main user journey dashboard component

import React, { useEffect, useState } from 'react';
import { UserJourney } from '../../types/user';
import { journeyService } from '../../services/journeyService';

interface JourneyAnalytics {
  userId: string;
  totalMilestonesCompleted: number;
  progressRate: number;
  estimatedCompletionDate: string;
  averageCompletionTime: number;
  engagementScore: number;
  completionRate: number;
  upcomingMilestones: Array<{ id: string; name: string; dueDate: string }>;
}

interface UserJourneyDashboardProps {
  userId?: string;
}

export const UserJourneyDashboard: React.FC<UserJourneyDashboardProps> = ({ userId }) => {
  const [journey, setJourney] = useState<UserJourney | null>(null);
  const [analytics, setAnalytics] = useState<JourneyAnalytics | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadJourneyData = async () => {
      try {
        setLoading(true);
        
        if (userId) {
          // Load specific user's journey
          const [journeyData, analyticsData] = await Promise.all([
            journeyService.getUserJourneyById(userId),
            journeyService.getJourneyAnalyticsById(userId),
          ]);
          setJourney(journeyData);
          setAnalytics(analyticsData);
        } else {
          // Load current user's journey
          const [journeyData, analyticsData] = await Promise.all([
            journeyService.getUserJourney(),
            journeyService.getJourneyAnalytics(),
          ]);
          setJourney(journeyData);
          setAnalytics(analyticsData);
        }
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load journey data');
      } finally {
        setLoading(false);
      }
    };

    loadJourneyData();
  }, [userId]);

  if (loading) {
    return <div className="loading">Loading journey data...</div>;
  }

  if (error) {
    return <div className="error">Error: {error}</div>;
  }

  return (
    <div className="user-journey-dashboard">
      <h2>Your Journey</h2>
      {journey && (
        <div className="journey-info">
          <div className="progress-bar">
            <div style={{ width: `${journey.progressPercentage}%` }} className="progress-fill">
              {journey.progressPercentage}%
            </div>
          </div>
          <p>Current Stage: <strong>{journey.currentStage}</strong></p>
          <p>Started: {new Date(journey.startDate).toLocaleDateString()}</p>
          <p>Completed Milestones: {journey.completedMilestones.length}</p>
        </div>
      )}
      {analytics && (
        <div className="analytics-info">
          <h3>Your Progress</h3>
          <ul>
            <li>Completion Rate: {(analytics.completionRate * 100).toFixed(2)}%</li>
            <li>Total Milestones: {analytics.totalMilestonesCompleted}</li>
            <li>Upcoming: {analytics.upcomingMilestones.length} milestones</li>
          </ul>
        </div>
      )}
    </div>
  );
};

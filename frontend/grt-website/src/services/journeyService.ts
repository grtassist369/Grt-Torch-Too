// frontend/grt-website/src/services/journeyService.ts
// Service for journey-related API calls

import apiClient from './apiClient';

export interface UserJourney {
  userId: string;
  currentStage: string;
  progressPercentage: number;
  completedMilestones: string[];
  startDate: string;
  updatedDate: string;
}

export interface Milestone {
  id: string;
  name: string;
  description: string;
  completedDate?: string;
  order: number;
}

export interface JourneyAnalytics {
  userId: string;
  totalMilestonesCompleted: number;
  progressRate: number;
  estimatedCompletionDate: string;
  averageCompletionTime: number;
  engagementScore: number;
  completionRate: number;
  upcomingMilestones: Array<{ id: string; name: string; dueDate: string }>;
}

export const journeyService = {
  /**
   * Get user journey status
   */
  async getUserJourney(): Promise<UserJourney> {
    return apiClient.get<UserJourney>('/journey');
  },

  /**
   * Get user journey by ID
   */
  async getUserJourneyById(userId: string): Promise<UserJourney> {
    return apiClient.get<UserJourney>(`/journey/${userId}`);
  },

  /**
   * Get journey milestones
   */
  async getMilestones(): Promise<Milestone[]> {
    return apiClient.get<Milestone[]>('/journey/milestones');
  },

  /**
   * Track a milestone
   */
  async trackMilestone(milestoneName: string): Promise<void> {
    return apiClient.post('/journey/milestones', { milestoneName });
  },

  /**
   * Get journey analytics
   */
  async getJourneyAnalytics(): Promise<JourneyAnalytics> {
    return apiClient.get<JourneyAnalytics>('/analytics/journey');
  },

  /**
   * Get journey analytics by user ID
   */
  async getJourneyAnalyticsById(userId: string): Promise<JourneyAnalytics> {
    return apiClient.get<JourneyAnalytics>(`/analytics/journey/${userId}`);
  },

  /**
   * Update journey status
   */
  async updateJourneyStatus(newStatus: string): Promise<UserJourney> {
    return apiClient.put<UserJourney>('/journey/status', { status: newStatus });
  },

  /**
   * Get journey recommendations
   */
  async getRecommendations(): Promise<string[]> {
    return apiClient.get<string[]>('/journey/recommendations');
  },

  /**
   * Complete journey
   */
  async completeJourney(): Promise<void> {
    return apiClient.post('/journey/complete', {});
  },
};

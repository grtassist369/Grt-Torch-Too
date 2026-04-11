// frontend/grt-website/src/services/journeyService.ts
// Service for journey-related API calls

import axios from 'axios';
import { JourneyState, JourneyAnalytics } from '../types/journey';

const API_BASE = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

export const journeyService = {
  /**
   * Get user journey status
   */
  async getUserJourney(userId: string): Promise<JourneyState> {
    const response = await axios.get(`${API_BASE}/journey/${userId}`);
    return response.data;
  },

  /**
   * Get journey analytics
   */
  async getJourneyAnalytics(userId: string): Promise<JourneyAnalytics> {
    const response = await axios.get(`${API_BASE}/analytics/journey/${userId}`);
    return response.data;
  },

  /**
   * Track a milestone
   */
  async trackMilestone(userId: string, milestoneName: string): Promise<boolean> {
    const response = await axios.post(`${API_BASE}/journey/${userId}/milestone`, {
      milestoneName,
    });
    return response.data.success;
  },

  /**
   * Update journey status
   */
  async updateJourneyStatus(userId: string, newStatus: string): Promise<boolean> {
    const response = await axios.put(`${API_BASE}/journey/${userId}/status`, {
      status: newStatus,
    });
    return response.data.success;
  },
};

// frontend/grt-website/src/services/businessService.ts
// Service for business-related API calls

import axios from 'axios';
import { BusinessAccount, BusinessAnalytics, BusinessTransaction } from '../types/business';

const API_BASE = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

export const businessService = {
  /**
   * Create new business account
   */
  async createBusinessAccount(business: Partial<BusinessAccount>): Promise<BusinessAccount> {
    const response = await axios.post(`${API_BASE}/business`, business);
    return response.data;
  },

  /**
   * Get business account details
   */
  async getBusinessAccount(businessId: string): Promise<BusinessAccount> {
    const response = await axios.get(`${API_BASE}/business/${businessId}`);
    return response.data;
  },

  /**
   * Update business account
   */
  async updateBusinessAccount(businessId: string, business: Partial<BusinessAccount>): Promise<boolean> {
    const response = await axios.put(`${API_BASE}/business/${businessId}`, business);
    return response.data.success;
  },

  /**
   * Get business transactions
   */
  async getTransactions(businessId: string): Promise<BusinessTransaction[]> {
    const response = await axios.get(`${API_BASE}/business/${businessId}/transactions`);
    return response.data;
  },

  /**
   * Get business analytics
   */
  async getAnalytics(businessId: string): Promise<BusinessAnalytics> {
    const response = await axios.get(`${API_BASE}/business/${businessId}/analytics`);
    return response.data;
  },

  /**
   * Verify business account
   */
  async verifyBusiness(businessId: string, verification: any): Promise<boolean> {
    const response = await axios.post(`${API_BASE}/business/${businessId}/verify`, verification);
    return response.data.success;
  },
};

// frontend/grt-website/src/services/businessService.ts
// Service for business-related API calls

import apiClient from './apiClient';

export interface BusinessAccount {
  id: string;
  userId: string;
  name: string;
  registrationNumber: string;
  industry: string;
  description: string;
  website?: string;
  status: 'pending' | 'verified' | 'suspended';
  createdDate: string;
}

export interface BusinessTransaction {
  id: string;
  businessId: string;
  amount: number;
  currency: string;
  type: 'income' | 'expense';
  description: string;
  date: string;
}

export interface BusinessAnalytics {
  businessId: string;
  totalRevenue: number;
  totalExpenses: number;
  netProfit: number;
  transactionCount: number;
  averageTransactionValue: number;
  growthRate: number;
  period: string;
}

export const businessService = {
  /**
   * Create new business account
   */
  async createBusinessAccount(business: Omit<BusinessAccount, 'id' | 'createdDate' | 'status'>): Promise<BusinessAccount> {
    return apiClient.post<BusinessAccount>('/business', business);
  },

  /**
   * Get business account details
   */
  async getBusinessAccount(businessId: string): Promise<BusinessAccount> {
    return apiClient.get<BusinessAccount>(`/business/${businessId}`);
  },

  /**
   * Update business account
   */
  async updateBusinessAccount(businessId: string, business: Partial<BusinessAccount>): Promise<BusinessAccount> {
    return apiClient.put<BusinessAccount>(`/business/${businessId}`, business);
  },

  /**
   * Get current user's business accounts
   */
  async getCurrentUserBusinesses(): Promise<BusinessAccount[]> {
    return apiClient.get<BusinessAccount[]>('/business/my-accounts');
  },

  /**
   * Get business transactions
   */
  async getTransactions(businessId: string): Promise<BusinessTransaction[]> {
    return apiClient.get<BusinessTransaction[]>(`/business/${businessId}/transactions`);
  },

  /**
   * Get business analytics
   */
  async getAnalytics(businessId: string, period?: string): Promise<BusinessAnalytics> {
    return apiClient.get<BusinessAnalytics>(`/business/${businessId}/analytics`, { params: { period } });
  },

  /**
   * Verify business account
   */
  async verifyBusiness(businessId: string, verificationData: any): Promise<void> {
    return apiClient.post(`/business/${businessId}/verify`, verificationData);
  },

  /**
   * Suspend business account
   */
  async suspendBusiness(businessId: string): Promise<void> {
    return apiClient.post(`/business/${businessId}/suspend`, {});
  },

  /**
   * Reactivate business account
   */
  async reactivateBusiness(businessId: string): Promise<void> {
    return apiClient.post(`/business/${businessId}/reactivate`, {});
  },

  /**
   * Add transaction
   */
  async addTransaction(businessId: string, transaction: Omit<BusinessTransaction, 'id'>): Promise<BusinessTransaction> {
    return apiClient.post<BusinessTransaction>(`/business/${businessId}/transactions`, transaction);
  },
};

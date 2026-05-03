// frontend/grt-website/src/services/marketService.ts
// Service for market-related API calls
import apiClient from './apiClient';

export interface MarketListing {
  id: string;
  userId: string;
  title: string;
  description: string;
  category: string;
  price?: number;
  currency?: string;
  status: 'draft' | 'published' | 'archived';
  createdDate: string;
  updatedDate: string;
}

export interface MarketLead {
  id: string;
  userId: string;
  title: string;
  description: string;
  category: string;
  status: 'open' | 'in-progress' | 'closed';
  createdDate: string;
  updatedDate: string;
}

export interface CreateListingRequest {
  title: string;
  description: string;
  category: string;
  price?: number;
  currency?: string;
}

export interface CreateLeadRequest {
  title: string;
  description: string;
  category: string;
}

export const marketService = {
  /**
   * Get market listings
   */
  async getListings(params?: { category?: string; status?: string }): Promise<MarketListing[]> {
    return apiClient.get<MarketListing[]>('/market/listings', { params });
  },

  /**
   * Get listing details
   */
  async getListingById(listingId: string): Promise<MarketListing> {
    return apiClient.get<MarketListing>(`/market/listings/${listingId}`);
  },

  /**
   * Create market listing
   */
  async createListing(listing: CreateListingRequest): Promise<MarketListing> {
    return apiClient.post<MarketListing>('/market/listings', listing);
  },

  /**
   * Update listing
   */
  async updateListing(listingId: string, listing: Partial<CreateListingRequest>): Promise<MarketListing> {
    return apiClient.put<MarketListing>(`/market/listings/${listingId}`, listing);
  },

  /**
   * Delete listing
   */
  async deleteListing(listingId: string): Promise<void> {
    return apiClient.delete(`/market/listings/${listingId}`);
  },

  /**
   * Publish listing
   */
  async publishListing(listingId: string): Promise<void> {
    return apiClient.post(`/market/listings/${listingId}/publish`, {});
  },

  /**
   * Archive listing
   */
  async archiveListing(listingId: string): Promise<void> {
    return apiClient.post(`/market/listings/${listingId}/archive`, {});
  },

  /**
   * Search market listings
   */
  async searchListings(searchTerm: string, category?: string): Promise<MarketListing[]> {
    return apiClient.post<MarketListing[]>('/market/search', { searchTerm, category });
  },

  /**
   * Get market leads
   */
  async getLeads(params?: { category?: string; status?: string }): Promise<MarketLead[]> {
    return apiClient.get<MarketLead[]>('/market/leads', { params });
  },

  /**
   * Get lead details
   */
  async getLeadById(leadId: string): Promise<MarketLead> {
    return apiClient.get<MarketLead>(`/market/leads/${leadId}`);
  },

  /**
   * Create market lead
   */
  async createLead(lead: CreateLeadRequest): Promise<MarketLead> {
    return apiClient.post<MarketLead>('/market/leads', lead);
  },

  /**
   * Update lead
   */
  async updateLead(leadId: string, lead: Partial<CreateLeadRequest>): Promise<MarketLead> {
    return apiClient.put<MarketLead>(`/market/leads/${leadId}`, lead);
  },

  /**
   * Delete lead
   */
  async deleteLead(leadId: string): Promise<void> {
    return apiClient.delete(`/market/leads/${leadId}`);
  },

  /**
   * Close lead
   */
  async closeLead(leadId: string): Promise<void> {
    return apiClient.post(`/market/leads/${leadId}/close`, {});
  },

  /**
   * Respond to lead
   */
  async respondToLead(leadId: string, response: string): Promise<void> {
    return apiClient.post(`/market/leads/${leadId}/respond`, { response });
  },
};

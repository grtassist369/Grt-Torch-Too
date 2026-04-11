// frontend/grt-website/src/services/marketService.ts
// Service for market-related API calls

import axios from 'axios';
import { MarketListing, MarketFeature } from '../types/journey';

const API_BASE = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

export const marketService = {
  /**
   * Get available market features
   */
  async getAvailableFeatures(userId: string): Promise<MarketFeature[]> {
    const response = await axios.get(`${API_BASE}/market/features`);
    return response.data;
  },

  /**
   * Activate market feature
   */
  async activateFeature(featureId: string): Promise<boolean> {
    const response = await axios.post(`${API_BASE}/market/features/${featureId}/activate`);
    return response.data.success;
  },

  /**
   * Get market listings
   */
  async getListings(userId: string): Promise<MarketListing[]> {
    const response = await axios.get(`${API_BASE}/market/listings`);
    return response.data;
  },

  /**
   * Create market listing
   */
  async createListing(listing: Partial<MarketListing>): Promise<MarketListing> {
    const response = await axios.post(`${API_BASE}/market/listings`, listing);
    return response.data;
  },

  /**
   * Search market listings
   */
  async searchListings(searchTerm: string, category?: string): Promise<MarketListing[]> {
    const response = await axios.post(`${API_BASE}/market/search`, {
      searchTerm,
      category,
    });
    return response.data;
  },

  /**
   * Deactivate listing
   */
  async deactivateListing(listingId: string): Promise<boolean> {
    const response = await axios.delete(`${API_BASE}/market/listings/${listingId}`);
    return response.data.success;
  },
};

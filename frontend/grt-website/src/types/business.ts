// frontend/grt-website/src/types/business.ts
// TypeScript type definitions for business-related data

export interface BusinessAccount {
  id: string;
  ownerId: string;
  businessName: string;
  businessRegistrationNumber?: string;
  taxIdentificationNumber?: string;
  website?: string;
  industry?: string;
  businessType?: string;
  isVerified: boolean;
  verificationStatus: 'Pending' | 'Verified' | 'Rejected';
  reputationScore: number;
  totalTransactions: number;
  createdDate: Date;
}

export interface BusinessTransaction {
  id: string;
  businessId: string;
  amount: number;
  transactionType: string;
  transactionDate: Date;
  description?: string;
}

export interface BusinessAnalytics {
  businessId: string;
  totalRevenue: number;
  totalTransactions: number;
  averageTransactionValue: number;
  activeListings: number;
  reputationScore: number;
}

export interface BusinessVerification {
  documentUrl: string;
  documentType: string;
  verificationNotes?: string;
}

// frontend/grt-website/src/types/user.ts
// TypeScript type definitions for user-related data

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  profileImageUrl?: string;
  isEmailVerified: boolean;
  isPhoneVerified: boolean;
  createdDate: Date;
}

export interface UserProfile {
  id: string;
  userId: string;
  bio?: string;
  profileImageUrl?: string;
  headline?: string;
  location?: string;
  website?: string;
  linkedInUrl?: string;
  twitterHandle?: string;
  profileCompleteness: number;
  averageRating: number;
}

export interface RegistrationData {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  country?: string;
  city?: string;
}

export interface LoginCredentials {
  email: string;
  password: string;
  rememberMe?: boolean;
}

export interface AuthToken {
  accessToken: string;
  refreshToken: string;
  expiresAt: Date;
}

export interface UserJourney {
  userId: string;
  currentStage: string;
  progressPercentage: number;
  completedMilestones: string[];
  startDate: string;
}

export interface TrustScore {
  userId: string;
  score: number;
  badge: string;
  percentile: number;
  lastUpdated: string;
}

export interface Skill {
  name: string;
  level: number;
  endorsements: number;
}

export interface PortfolioItem {
  id: string;
  title: string;
  description?: string;
  link?: string;
  createdDate: Date;
}

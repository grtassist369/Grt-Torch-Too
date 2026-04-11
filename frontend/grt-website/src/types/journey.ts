// frontend/grt-website/src/types/journey.ts
// TypeScript type definitions for journey-related data

export interface JourneyStage {
  name: string;
  description: string;
  isCompleted: boolean;
  completionPercentage: number;
  completedDate?: Date;
}

export interface JourneyMilestone {
  id: string;
  userId: string;
  milestoneName: string;
  description?: string;
  isCompleted: boolean;
  completedDate?: Date;
  reward?: MilestoneReward;
}

export interface MilestoneReward {
  points: number;
  badge?: string;
  bonus?: string;
}

export interface JourneyAnalytics {
  userId: string;
  totalMilestonesCompleted: number;
  completionRate: number;
  timeToCompletion: string;
  upcomingMilestones: string[];
}

export interface JourneyState {
  userId: string;
  currentStage: string;
  progressPercentage: number;
  completedMilestones: JourneyMilestone[];
  startDate: Date;
  lastActivityDate?: Date;
}

export interface MarketListing {
  id: string;
  userId: string;
  title: string;
  description?: string;
  category: string;
  price: number;
  currency: string;
  isActive: boolean;
  viewCount: number;
  createdDate: Date;
}

export interface MarketFeature {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;
  activationDate: Date;
}

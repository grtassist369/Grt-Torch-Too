import apiClient from './apiClient';

export interface UserProfile {
  id: string;
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  bio?: string;
  profileImageUrl?: string;
  headline?: string;
  location?: string;
  website?: string;
  linkedInUrl?: string;
  twitterHandle?: string;
  profileCompleteness: number;
  averageRating: number;
  isEmailVerified: boolean;
  isPhoneVerified: boolean;
  createdDate: string;
}

export interface UpdateProfileRequest {
  firstName?: string;
  lastName?: string;
  bio?: string;
  headline?: string;
  location?: string;
  website?: string;
  linkedInUrl?: string;
  twitterHandle?: string;
}

export interface TrustScore {
  userId: string;
  score: number;
  badge: string;
  percentile: number;
  lastUpdated: string;
}

export interface Skill {
  id: string;
  name: string;
  level: number;
  endorsements: number;
}

export interface PortfolioItem {
  id: string;
  title: string;
  description?: string;
  link?: string;
  createdDate: string;
}

class UserService {
  async getProfile(): Promise<UserProfile> {
    return apiClient.get<UserProfile>('/identity/profile');
  }

  async updateProfile(profile: UpdateProfileRequest): Promise<UserProfile> {
    return apiClient.put<UserProfile>('/identity/profile', profile);
  }

  async getProfileById(userId: string): Promise<UserProfile> {
    return apiClient.get<UserProfile>(`/identity/profile/${userId}`);
  }

  async getTrustScore(): Promise<TrustScore> {
    return apiClient.get<TrustScore>('/trust/score');
  }

  async getTrustScoreById(userId: string): Promise<TrustScore> {
    return apiClient.get<TrustScore>(`/trust/score/${userId}`);
  }

  async getTrustFactors(): Promise<any> {
    return apiClient.get('/trust/factors');
  }

  async verifyEmail(code: string): Promise<void> {
    return apiClient.post('/identity/verify-email', { code });
  }

  async verifyPhone(code: string): Promise<void> {
    return apiClient.post('/identity/verify-phone', { code });
  }

  async getSkills(): Promise<Skill[]> {
    return apiClient.get<Skill[]>('/identity/skills');
  }

  async addSkill(skill: Omit<Skill, 'id'>): Promise<Skill> {
    return apiClient.post<Skill>('/identity/skills', skill);
  }

  async updateSkill(skillId: string, skill: Omit<Skill, 'id'>): Promise<Skill> {
    return apiClient.put<Skill>(`/identity/skills/${skillId}`, skill);
  }

  async deleteSkill(skillId: string): Promise<void> {
    return apiClient.delete(`/identity/skills/${skillId}`);
  }

  async getPortfolio(): Promise<PortfolioItem[]> {
    return apiClient.get<PortfolioItem[]>('/identity/portfolio');
  }

  async addPortfolioItem(item: Omit<PortfolioItem, 'id' | 'createdDate'>): Promise<PortfolioItem> {
    return apiClient.post<PortfolioItem>('/identity/portfolio', item);
  }

  async updatePortfolioItem(
    itemId: string,
    item: Omit<PortfolioItem, 'id' | 'createdDate'>
  ): Promise<PortfolioItem> {
    return apiClient.put<PortfolioItem>(`/identity/portfolio/${itemId}`, item);
  }

  async deletePortfolioItem(itemId: string): Promise<void> {
    return apiClient.delete(`/identity/portfolio/${itemId}`);
  }
}

export default new UserService();

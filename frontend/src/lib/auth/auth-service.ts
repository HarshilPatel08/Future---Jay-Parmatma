'use client';

import { apiClient } from '../api/client';
import { LoginRequest, LoginResponse, RegisterRequest, RegisterResponse, User } from '@/types/auth';

class AuthService {
  private accessToken: string | null = null;
  private user: User | null = null;

  constructor() {
    if (typeof window !== 'undefined') {
      // Load token from memory (HttpOnly cookies handle refresh token)
      this.accessToken = sessionStorage.getItem('accessToken');
      const userStr = sessionStorage.getItem('user');
      if (userStr) {
        try {
          this.user = JSON.parse(userStr);
        } catch (error) {
          console.error('Error parsing user from storage:', error);
        }
      }
    }
  }

  async login(credentials: LoginRequest): Promise<LoginResponse> {
    const response = await apiClient.post<LoginResponse>('/api/auth/login', credentials);
    
    this.accessToken = response.accessToken;
    this.user = response.user;
    
    if (typeof window !== 'undefined') {
      sessionStorage.setItem('accessToken', this.accessToken);
      sessionStorage.setItem('user', JSON.stringify(this.user));
    }
    
    return response;
  }

  async register(data: RegisterRequest): Promise<RegisterResponse> {
    return apiClient.post<RegisterResponse>('/api/auth/register', data);
  }

  async logout(): Promise<void> {
    try {
      await apiClient.post('/api/auth/logout', {});
    } catch (error) {
      console.error('Logout error:', error);
    } finally {
      this.clearAuth();
    }
  }

  async refreshToken(): Promise<void> {
    try {
      // Refresh token is in HttpOnly cookie, backend handles it
      const response = await apiClient.post<{ accessToken: string; expiresIn: number }>('/api/auth/refresh', {});
      this.accessToken = response.accessToken;
      
      if (typeof window !== 'undefined') {
        sessionStorage.setItem('accessToken', this.accessToken);
      }
    } catch (error) {
      console.error('Token refresh error:', error);
      this.clearAuth();
      throw error;
    }
  }

  async getCurrentUser(): Promise<User | null> {
    try {
      const user = await apiClient.get<User>('/api/auth/me');
      this.user = user;
      
      if (typeof window !== 'undefined') {
        sessionStorage.setItem('user', JSON.stringify(user));
      }
      
      return user;
    } catch (error) {
      console.error('Get current user error:', error);
      this.clearAuth();
      return null;
    }
  }

  getAccessToken(): string | null {
    return this.accessToken;
  }

  getUser(): User | null {
    return this.user;
  }

  getUserRoles(): string[] {
    return this.user?.roles || [];
  }

  getUserPermissions(): string[] {
    return this.user?.permissions || [];
  }

  hasRole(role: string): boolean {
    return this.getUserRoles().includes(role);
  }

  hasPermission(permission: string): boolean {
    return this.getUserPermissions().includes(permission);
  }

  isAuthenticated(): boolean {
    return !!this.accessToken && !!this.user;
  }

  private clearAuth(): void {
    this.accessToken = null;
    this.user = null;
    
    if (typeof window !== 'undefined') {
      sessionStorage.removeItem('accessToken');
      sessionStorage.removeItem('user');
    }
  }
}

export const authService = new AuthService();

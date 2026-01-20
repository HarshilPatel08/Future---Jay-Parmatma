import axios, { AxiosError, AxiosInstance, AxiosRequestConfig, InternalAxiosRequestConfig } from 'axios';
import { v4 as uuidv4 } from 'uuid';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

export interface ApiError {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;

  constructor(message: string, status?: number, data?: ApiError) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.title = data?.title;
    this.detail = data?.detail;
    this.errors = data?.errors;
  }
}

class ApiClient {
  private client: AxiosInstance;
  private correlationId: string | null = null;

  constructor(baseUrl: string = API_BASE_URL) {
    this.client = axios.create({
      baseURL: baseUrl,
      timeout: 30000,
      withCredentials: true, // Include cookies for refresh token
      headers: {
        'Content-Type': 'application/json',
      },
    });

    this.setupInterceptors();
  }

  private setupInterceptors(): void {
    // Request interceptor: Add correlation ID and auth token
    this.client.interceptors.request.use(
      (config: InternalAxiosRequestConfig) => {
        // Generate or reuse correlation ID
        if (!this.correlationId) {
          this.correlationId = uuidv4();
        }
        config.headers['X-Correlation-Id'] = this.correlationId;

        // Add auth token if available (from memory, not cookie)
        const accessToken = this.getAccessToken();
        if (accessToken) {
          config.headers['Authorization'] = `Bearer ${accessToken}`;
        }

        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor: Handle errors and token refresh
    this.client.interceptors.response.use(
      (response) => {
        // Store correlation ID from response if present
        const responseCorrelationId = response.headers['x-correlation-id'];
        if (responseCorrelationId) {
          this.correlationId = responseCorrelationId;
        }
        return response;
      },
      async (error: AxiosError) => {
        const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };

        // Handle 401 Unauthorized - try token refresh
        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;

          try {
            // Attempt to refresh token
            await this.refreshToken();
            
            // Retry original request with new token
            const accessToken = this.getAccessToken();
            if (accessToken && originalRequest.headers) {
              originalRequest.headers['Authorization'] = `Bearer ${accessToken}`;
            }
            
            return this.client(originalRequest);
          } catch (refreshError) {
            // Refresh failed, clear auth and redirect to login
            this.clearAuth();
            if (typeof window !== 'undefined') {
              window.location.href = '/login';
            }
            return Promise.reject(refreshError);
          }
        }

        // Handle other errors
        const apiError = this.handleError(error);
        return Promise.reject(apiError);
      }
    );
  }

  private handleError(error: AxiosError): ApiError {
    if (error.response) {
      const data = error.response.data as ApiError;
      return new ApiError(
        data.detail || data.title || error.message,
        error.response.status,
        data
      );
    }

    if (error.request) {
      return new ApiError('Network error: Unable to reach server', 0);
    }

    return new ApiError(error.message || 'An unexpected error occurred', 0);
  }

  private getAccessToken(): string | null {
    if (typeof window === 'undefined') return null;
    return sessionStorage.getItem('accessToken');
  }

  private setAccessToken(token: string | null): void {
    if (typeof window === 'undefined') return;
    if (token) {
      sessionStorage.setItem('accessToken', token);
    } else {
      sessionStorage.removeItem('accessToken');
    }
  }

  private async refreshToken(): Promise<void> {
    try {
      const response = await this.client.post<{ accessToken: string; expiresIn: number }>('/api/auth/refresh');
      this.setAccessToken(response.data.accessToken);
    } catch (error) {
      this.clearAuth();
      throw error;
    }
  }

  private clearAuth(): void {
    this.setAccessToken(null);
    if (typeof window !== 'undefined') {
      sessionStorage.removeItem('user');
    }
  }

  setCorrelationId(id: string | null): void {
    this.correlationId = id;
  }

  getCorrelationId(): string | null {
    return this.correlationId;
  }

  async get<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.client.get<T>(url, config);
    return response.data;
  }

  async post<T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.client.post<T>(url, data, config);
    return response.data;
  }

  async put<T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.client.put<T>(url, data, config);
    return response.data;
  }

  async patch<T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.client.patch<T>(url, data, config);
    return response.data;
  }

  async delete<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.client.delete<T>(url, config);
    return response.data;
  }
}

export const apiClient = new ApiClient();

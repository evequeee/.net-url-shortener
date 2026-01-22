import axios from 'axios';
import type { 
  LoginRequest, 
  RegisterRequest, 
  AuthResponse,
  ShortUrlResponse,
  ShortUrlDetailsResponse,
  CreateShortUrlRequest,
  AboutInfoResponse,
  UpdateAboutInfoRequest
} from '../types/api';

const API_BASE_URL = '/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
    }
    return Promise.reject(error);
  }
);

// ========== Auth API ==========

export const authApi = {
  login: async (data: LoginRequest): Promise<AuthResponse> => {
    const response = await api.post<AuthResponse>('/auth/login', data);
    return response.data;
  },

  register: async (data: RegisterRequest): Promise<AuthResponse> => {
    const response = await api.post<AuthResponse>('/auth/register', data);
    return response.data;
  },
};

// ========== Short URLs API ==========

export const shortUrlsApi = {
  getAll: async (): Promise<ShortUrlResponse[]> => {
    const response = await api.get<ShortUrlResponse[]>('/shorturls');
    return response.data;
  },

  getById: async (id: number): Promise<ShortUrlDetailsResponse> => {
    const response = await api.get<ShortUrlDetailsResponse>(`/shorturls/${id}`);
    return response.data;
  },

  create: async (data: CreateShortUrlRequest): Promise<ShortUrlResponse> => {
    const response = await api.post<ShortUrlResponse>('/shorturls', data);
    return response.data;
  },

  delete: async (id: number): Promise<void> => {
    await api.delete(`/shorturls/${id}`);
  },
};

// ========== About API ==========

export const aboutApi = {
  get: async (): Promise<AboutInfoResponse> => {
    const response = await api.get<AboutInfoResponse>('/about');
    return response.data;
  },

  update: async (data: UpdateAboutInfoRequest): Promise<AboutInfoResponse> => {
    const response = await api.put<AboutInfoResponse>('/about', data);
    return response.data;
  },
};

export default api;

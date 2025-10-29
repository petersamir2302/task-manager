import axios from 'axios';
import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  Project,
  ProjectDetails,
  CreateProjectRequest,
  Task,
  CreateTaskRequest,
  UpdateTaskRequest,
  User
} from '../types';

const API_BASE_URL = 'http://localhost:5199/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auth API
export const authAPI = {
  register: (data: RegisterRequest) =>
    api.post<AuthResponse>('/auth/register', data),
  
  login: (data: LoginRequest) =>
    api.post<AuthResponse>('/auth/login', data),
  
  getCurrentUser: () =>
    api.get<User>('/auth/me'),
};

// Projects API
export const projectsAPI = {
  getAll: () =>
    api.get<Project[]>('/projects'),
  
  getById: (id: number) =>
    api.get<ProjectDetails>(`/projects/${id}`),
  
  create: (data: CreateProjectRequest) =>
    api.post<Project>('/projects', data),
  
  update: (id: number, data: Partial<CreateProjectRequest>) =>
    api.put<Project>(`/projects/${id}`, data),
  
  delete: (id: number) =>
    api.delete(`/projects/${id}`),
};

// Tasks API
export const tasksAPI = {
  getAll: (projectId: number) =>
    api.get<Task[]>(`/projects/${projectId}/tasks`),
  
  getById: (projectId: number, taskId: number) =>
    api.get<Task>(`/projects/${projectId}/tasks/${taskId}`),
  
  create: (projectId: number, data: CreateTaskRequest) =>
    api.post<Task>(`/projects/${projectId}/tasks`, data),
  
  update: (projectId: number, taskId: number, data: UpdateTaskRequest) =>
    api.put<Task>(`/projects/${projectId}/tasks/${taskId}`, data),
  
  delete: (projectId: number, taskId: number) =>
    api.delete(`/projects/${projectId}/tasks/${taskId}`),
};

export default api;


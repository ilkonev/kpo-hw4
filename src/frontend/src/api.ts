import axios from 'axios';

const API_BASE_URL = 'http://localhost:8080';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: true,
});

api.interceptors.request.use((config) => {
  const userId = localStorage.getItem('userId') || 'test-user-123';
  config.headers['user-id'] = userId;
  return config;
});

export interface AccountResponse {
  balance: number;
}

export interface DepositRequest {
  amount: number;
}

export interface CreateOrderRequest {
  description: string;
  amount: number;
}

export interface OrderDto {
  id: string;
  userId: string;
  description: string;
  amount: number;
  status: number;
  createdAt: string;
  updatedAt?: string;
}

export interface GetOrdersResponse {
  orders: OrderDto[];
}

export interface GetOrderResponse {
  order: OrderDto;
}

export const accountApi = {
  createAccount: () => api.post('/api/accounts'),

  deposit: (amount: number) =>
    api.post('/api/accounts/deposit', { amount }),

  getBalance: () => api.get<AccountResponse>('/api/accounts/balance'),
};

export const orderApi = {
  createOrder: (description: string, amount: number) =>
    api.post('/api/orders', { description, amount }),

  getOrders: () => api.get<GetOrdersResponse>('/api/orders'),

  getOrder: (orderId: string) =>
    api.get<GetOrderResponse>(`/api/orders/${orderId}`),
};

export default api;

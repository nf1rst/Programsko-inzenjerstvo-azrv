import { request } from '../api/httpClient.js';

export const authService = {
    logout: () => request('/api/auth/logout', { method: 'POST' })
};

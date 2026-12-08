import { request } from '../api/httpClient.js';

export const adminService = {
    getUsers: () => request('/api/admin/users')
};

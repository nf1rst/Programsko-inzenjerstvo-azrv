import { request } from '../api/httpClient.js';

export const profileService = {
    getMine: () => request('/api/profile')
};

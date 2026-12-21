import { json, request } from '../api/httpClient.js';

// Sve što komponente trebaju znati o oglasima na API-ju.
export const adService = {
    getActive: () => request('/api/advertisement/active'),
    getById: id => request(`/api/advertisement/${id}`),
    getCreateOptions: () => request('/api/advertisement/create-options'),
    create: ad => request('/api/advertisement/create', json('POST', ad))
};

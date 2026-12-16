import { json, request } from '../api/httpClient.js';

export const locationService = {
    create: address => request('/api/location/create', json('POST', { address }))
};

import { request } from '../api/httpClient.js';

export const meetingService = {
    getMine: () => request('/api/meeting/mine'),
    finish: id => request(`/api/meeting/${id}/finish`, { method: 'POST' })
};

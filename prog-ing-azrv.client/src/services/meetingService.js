import { request } from '../api/httpClient.js';

export const meetingService = {
    getMine: () => request('/api/meeting/mine'),
    finish: id => request(`/api/meeting/${id}/finish`, { method: 'POST' }),
    createRequest: adId => request('/api/meeting/request', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ adId })
    }),
    getSent: () => request('/api/meeting/requests/sent'),
    getReceived: () => request('/api/meeting/requests/received'),
    accept: id => request(`/api/meeting/requests/${id}/accept`, { method: 'POST' }),
    decline: id => request(`/api/meeting/requests/${id}/decline`, { method: 'POST' })
};

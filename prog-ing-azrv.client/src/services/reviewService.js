import { request } from '../api/httpClient.js';

export const reviewService = {
    create: review => request('/api/meetingReview/create', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(review)
    }),
    getAboutUser: userId => request(`/api/meetingReview/about/${userId}`)
};

import { useCallback } from 'react';
import { meetingService } from '../services/meetingService.js';
import { useAsync } from './useAsync.js';

// Servis se može zamijeniti (npr. lažnim u testu) jer ga hook prima kao parametar.
// Za ponovni dohvat roditelj mijenja `key` komponente, kako useAsync i nalaže.
export function useReceivedRequests(service = meetingService) {
    const loader = useCallback(() => service.getReceived(), [service]);
    return useAsync(loader);
}

export function useSentRequests(service = meetingService) {
    const loader = useCallback(() => service.getSent(), [service]);
    return useAsync(loader);
}

import { useCallback } from 'react';
import { adService } from '../services/adService.js';
import { useAsync } from './useAsync.js';

// Servis se može zamijeniti (npr. lažnim u testu) jer ga hook prima kao parametar.
export function useActiveAds(service = adService) {
    const loader = useCallback(() => service.getActive(), [service]);
    return useAsync(loader);
}

export function useAd(id, service = adService) {
    const loader = useCallback(() => service.getById(id), [service, id]);
    return useAsync(loader);
}

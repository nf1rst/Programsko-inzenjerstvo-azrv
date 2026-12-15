import { useEffect, useState } from 'react';
import { profileService } from '../services/profileService.js';

// Prijavljeni korisnik kao pomoćni podatak: greška se namjerno ne prikazuje
// jer zaslon mora raditi i kad profil nije dostupan.
export function useCurrentUser(service = profileService) {
    const [user, setUser] = useState(null);

    useEffect(() => {
        let cancelled = false;
        service.getMine()
            .then(data => { if (!cancelled) setUser(data); })
            .catch(() => { });
        return () => { cancelled = true; };
    }, [service]);

    return user;
}

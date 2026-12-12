import { useEffect, useState } from 'react';

// Generički hook: pokrene loader i vrati { data, error, loading }.
// Loader mora biti stabilan (useCallback); za novi zahtjev roditelj promijeni `key` komponente.
export function useAsync(loader) {
    const [state, setState] = useState({ data: null, error: '', loading: true });

    useEffect(() => {
        let cancelled = false;
        loader()
            .then(data => { if (!cancelled) setState({ data, error: '', loading: false }); })
            .catch(e => { if (!cancelled) setState({ data: null, error: e.message, loading: false }); });
        return () => { cancelled = true; };
    }, [loader]);

    return state;
}

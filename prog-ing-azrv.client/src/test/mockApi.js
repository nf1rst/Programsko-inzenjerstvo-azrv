import { expect, vi } from 'vitest';

export function mockApi(routes) {
    async function fetchMock(url, { method = 'GET', body } = {}) {
        const key = `${method} ${url}`;
        const handler = routes[key];
        // Komponente hvataju greške iz fetch poziva, pa i neočekivana ruta mora srušiti test.
        expect.soft(handler, `Neočekivan zahtjev ${key}`).toBeTypeOf('function');
        return handler(body ? JSON.parse(body) : undefined);
    }
    vi.stubGlobal('fetch', fetchMock);
}

export const respond = status => () => new Response(null, { status });

export function jsonSequence(...values) {
    const load = vi.fn();
    for (const value of values) load.mockResolvedValueOnce(Response.json(value));
    return load;
}

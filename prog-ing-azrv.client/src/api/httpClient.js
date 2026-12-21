export class ApiError extends Error {
    constructor(message, status) {
        super(message);
        this.status = status;
    }
}

const STATUS_MESSAGES = {
    401: 'Prijava je istekla. Prijavi se ponovno.',
    403: 'Nemaš pravo pristupa ovom sadržaju.',
    404: 'Traženi sadržaj ne postoji.'
};

// Opcije za zahtjev s JSON tijelom, da ih servisi ne ponavljaju.
export const json = (method, body) => ({
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
});

// Jedino mjesto koje zna kako se razgovara s API-jem (cookie auth, JSON, poruke grešaka).
export async function request(path, options = {}) {
    let response;
    try {
        response = await fetch(path, { credentials: 'include', ...options });
    } catch {
        throw new ApiError('Server nije dostupan.', 0);
    }

    if (!response.ok) {
        throw new ApiError(STATUS_MESSAGES[response.status] ?? 'Radnja nije uspjela. Pokušaj ponovno.', response.status);
    }

    const text = await response.text();
    return text ? JSON.parse(text) : null;
}

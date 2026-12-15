export const MAX_DESCRIPTION = 500;

// Čista provjera forme "Novi oglas": vrati poruku greške ili prazan string.
export function validateAdForm({ skillId, mode, locationId, description }) {
    if (!skillId) return 'Odaberi vještinu iz svoje liste ponude.';
    if (![1, 2].includes(Number(mode))) return 'Odaberi način razmjene.';
    if (!locationId) return 'Odaberi ili dodaj lokaciju.';
    if (description.length > MAX_DESCRIPTION) return `Opis može imati najviše ${MAX_DESCRIPTION} znakova.`;
    return '';
}

// Poruka za grešku koju vrati server (status dolazi iz ApiError-a).
export function adErrorMessage(error) {
    if (error.status === 404) return 'Vještina ili lokacija više ne postoje. Osvježi stranicu.';
    if (error.status === 400) return 'Provjeri unesene podatke i pokušaj ponovno.';
    return error.message;
}

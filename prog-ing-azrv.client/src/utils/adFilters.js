const normalize = value => (value ?? '').toLowerCase();

const matchesQuery = (ad, { query }) => {
    const q = normalize(query).trim();
    if (!q) return true;
    return [ad.skillName, ad.description, ad.userName].some(field => normalize(field).includes(q));
};

const matchesCategory = (ad, { category }) => !category || ad.categoryName === category;

// Novi filter = samo nova funkcija u ovom popisu, ostatak koda se ne mijenja.
const FILTERS = [matchesQuery, matchesCategory];

export const filterAds = (ads, criteria) => ads.filter(ad => FILTERS.every(match => match(ad, criteria)));

export const getCategories = ads =>
    [...new Set(ads.map(ad => ad.categoryName).filter(Boolean))].sort((a, b) => a.localeCompare(b, 'hr'));

import { useMemo, useState } from 'react';
import './Ads.css';
import AdCard from '../components/AdCard.jsx';
import AdFilters from '../components/AdFilters.jsx';
import TopBar from '../components/TopBar.jsx';
import { useActiveAds } from '../hooks/useAds.js';
import { filterAds, getCategories } from '../utils/adFilters.js';

export default function AdsPage({ onBack, onLogout, onOpenAd }) {
    const { data: ads, error, loading } = useActiveAds();
    const [query, setQuery] = useState('');
    const [category, setCategory] = useState('');

    const categories = useMemo(() => getCategories(ads ?? []), [ads]);
    const visibleAds = useMemo(() => filterAds(ads ?? [], { query, category }), [ads, query, category]);

    return <main className="ads-page">
        <TopBar title="Aktivni oglasi" onBack={onBack} onLogout={onLogout} />
        <AdFilters
            query={query}
            onQueryChange={setQuery}
            category={category}
            categories={categories}
            onCategoryChange={setCategory}
        />
        {loading && <p className="ads-message">Učitavanje oglasa…</p>}
        {error && <p className="ads-message ads-error" role="alert">{error}</p>}
        {ads && (visibleAds.length
            ? <ul className="ads-list">{visibleAds.map(ad => <AdCard key={ad.id} ad={ad} onOpen={onOpenAd} />)}</ul>
            : <p className="ads-message">{ads.length ? 'Nema oglasa za zadane kriterije.' : 'Trenutno nema aktivnih oglasa.'}</p>)}
    </main>;
}

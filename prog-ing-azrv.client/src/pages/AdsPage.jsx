import { useMemo, useState } from 'react';
import './Ads.css';
import AdCard from '../components/AdCard.jsx';
import AdFilters from '../components/AdFilters.jsx';
import TopBar from '../components/TopBar.jsx';
import { useActiveAds } from '../hooks/useAds.js';
import { filterAds, getCategories } from '../utils/adFilters.js';
import { request } from '../api/httpClient.js';

export default function AdsPage({ onBack, onLogout, onOpenAd }) {
    const { data: ads, error, loading } = useActiveAds();
    const [query, setQuery] = useState('');
    const [category, setCategory] = useState('');
    const [showCreate, setShowCreate] = useState(false);
    const [offers, setOffers] = useState([]);
    const [locations, setLocations] = useState([]);
    const [skillId, setSkillId] = useState('');
    const [mode, setMode] = useState('1');
    const [locationId, setLocationId] = useState('');
    const [description, setDescription] = useState('');
    const [createError, setCreateError] = useState('');
    const [creating, setCreating] = useState(false);

    async function openCreateForm() {
        setCreateError('');
        try {
            const [myOffers, allLocations] = await Promise.all([
                request('/api/userskill/offers'),
                request('/api/location/all')
            ]);
            setOffers(myOffers ?? []);
            setLocations(allLocations ?? []);
            setSkillId('');
            setLocationId('');
            setShowCreate(true);
        } catch (e) {
            setCreateError(e.message);
        }
    }

    async function createAd(event) {
        event.preventDefault();
        setCreating(true);
        setCreateError('');
        try {
            await request('/api/advertisement/create', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    skillId: Number(skillId),
                    mode: Number(mode),
                    locationId: Number(locationId),
                    description
                })
            });
            setShowCreate(false);
            window.location.reload();
        } catch (e) {
            setCreateError(e.message);
        } finally {
            setCreating(false);
        }
    }

    const categories = useMemo(() => getCategories(ads ?? []), [ads]);
    const visibleAds = useMemo(() => filterAds(ads ?? [], { query, category }), [ads, query, category]);

    return <main className="ads-page">
        <TopBar title="Aktivni oglasi" onBack={onBack} onLogout={onLogout} />
        <div className="ads-create-actions">
            <button type="button" className="ads-create-button" onClick={openCreateForm}>Kreiraj oglas</button>
        </div>
        {createError && <p className="ads-message ads-error" role="alert">{createError}</p>}
        {showCreate && <section className="ads-create-panel">
            <h2>Kreiranje oglasa</h2>
            {offers.length === 0 ? <p>Na listi ponude nemaš nijednu vještinu. Dodaj vještinu u svom profilu.</p> :
                locations.length === 0 ? <p>Nema dostupnih lokacija za odabir.</p> :
                <form className="ads-create-form" onSubmit={createAd}>
                    <label>Vještina s liste ponude
                        <select required value={skillId} onChange={e => setSkillId(e.target.value)}>
                            <option value="">Odaberi vještinu</option>
                            {offers.map(skill => <option key={skill.id} value={skill.skillId}>{skill.skillName}</option>)}
                        </select>
                    </label>
                    <label>Način razmjene
                        <select value={mode} onChange={e => setMode(e.target.value)}>
                            <option value="1">Uživo</option>
                            <option value="2">Online</option>
                        </select>
                    </label>
                    <label>Lokacija
                        <select required value={locationId} onChange={e => setLocationId(e.target.value)}>
                            <option value="">Odaberi lokaciju</option>
                            {locations.map(location => <option key={location.id} value={location.id}>{location.address}</option>)}
                        </select>
                    </label>
                    <label>Opis oglasa
                        <textarea maxLength="2000" value={description} onChange={e => setDescription(e.target.value)} placeholder="Opiši što nudiš..." />
                    </label>
                    <div className="ads-create-form-actions">
                        <button type="submit" disabled={creating || !skillId || !locationId}>{creating ? 'Kreiranje…' : 'Objavi oglas'}</button>
                        <button type="button" onClick={() => setShowCreate(false)}>Odustani</button>
                    </div>
                </form>}
            <button type="button" className="ads-create-close" onClick={() => setShowCreate(false)}>Zatvori</button>
        </section>}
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

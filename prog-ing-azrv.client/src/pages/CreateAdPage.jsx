import { useState } from 'react';
import './Ads.css';
import './AdForm.css';
import TopBar from '../components/TopBar.jsx';
import { useAsync } from '../hooks/useAsync.js';
import { adService } from '../services/adService.js';
import { locationService } from '../services/locationService.js';
import { MAX_DESCRIPTION, adErrorMessage, validateAdForm } from '../utils/adValidation.js';

export default function CreateAdPage({ onBack, onLogout, onCreated }) {
    const { data, error: loadError, loading } = useAsync(adService.getCreateOptions);
    const [refreshed, setRefreshed] = useState(null);
    const [skillId, setSkillId] = useState('');
    const [mode, setMode] = useState('1');
    const [locationId, setLocationId] = useState('');
    const [description, setDescription] = useState('');
    const [newAddress, setNewAddress] = useState('');
    const [addingLocation, setAddingLocation] = useState(false);
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);

    const options = refreshed ?? data;

    async function addLocation() {
        const address = newAddress.trim();
        if (!address) { setError('Upiši adresu nove lokacije.'); return; }
        const existing = options.locations.find(l => l.address.toLowerCase() === address.toLowerCase());
        if (existing) { setLocationId(String(existing.id)); setAddingLocation(false); setNewAddress(''); return; }
        setBusy(true);
        setError('');
        try {
            await locationService.create(address);
            const fresh = await adService.getCreateOptions();
            setRefreshed(fresh);
            const created = fresh.locations.find(l => l.address === address);
            if (created) setLocationId(String(created.id));
            setAddingLocation(false);
            setNewAddress('');
        } catch (e) {
            setError(e.message);
        } finally {
            setBusy(false);
        }
    }

    async function submit(e) {
        e.preventDefault();
        const values = { skillId, mode, locationId, description };
        const problem = validateAdForm(values);
        if (problem) { setError(problem); return; }
        setBusy(true);
        setError('');
        try {
            await adService.create({
                skillId: Number(skillId),
                mode: Number(mode),
                locationId: Number(locationId),
                description: description.trim() || null
            });
            onCreated();
        } catch (err) {
            setError(adErrorMessage(err));
            setBusy(false);
        }
    }

    return <main className="ads-page">
        <TopBar title="Novi oglas" onBack={onBack} onLogout={onLogout} />
        {loading && <p className="ads-message">Učitavanje…</p>}
        {loadError && <p className="ads-message ads-error" role="alert">{loadError}</p>}
        {options && options.offeredSkills.length === 0 && <p className="ads-message">
            Nemaš vještina u listi ponude. Dodaj ih na profilu pa se vrati ovdje.
        </p>}
        {options && options.offeredSkills.length > 0 && <form className="ads-form" onSubmit={submit} noValidate>
            <label>Vještina iz moje liste ponude
                <select value={skillId} onChange={e => setSkillId(e.target.value)}>
                    <option value="">Odaberi vještinu</option>
                    {options.offeredSkills.map(s => <option key={s.skillId} value={s.skillId}>{s.skillName}</option>)}
                </select>
            </label>

            <label>Način razmjene
                <select value={mode} onChange={e => setMode(e.target.value)}>
                    <option value="1">Uživo</option>
                    <option value="2">Online</option>
                </select>
            </label>

            <label>Lokacija
                <select value={locationId} onChange={e => setLocationId(e.target.value)}>
                    <option value="">Odaberi lokaciju</option>
                    {options.locations.map(l => <option key={l.id} value={l.id}>{l.address}</option>)}
                </select>
            </label>
            {addingLocation
                ? <div className="ads-inline">
                    <input value={newAddress} placeholder="Adresa nove lokacije" onChange={e => setNewAddress(e.target.value)} />
                    <button type="button" className="ads-primary" disabled={busy} onClick={addLocation}>Dodaj</button>
                    <button type="button" className="ads-secondary" onClick={() => setAddingLocation(false)}>Odustani</button>
                </div>
                : <button type="button" className="ads-link" onClick={() => setAddingLocation(true)}>+ Nova lokacija</button>}

            <label>Opis (nije obavezan)
                <textarea rows={5} maxLength={MAX_DESCRIPTION} value={description}
                    onChange={e => setDescription(e.target.value)}
                    placeholder="Što nudiš, kada si dostupan, što očekuješ zauzvrat…" />
                <small>{description.length}/{MAX_DESCRIPTION}</small>
            </label>

            {error && <p className="ads-note ads-note-error" role="alert">{error}</p>}
            <button className="ads-primary ads-submit" disabled={busy}>{busy ? 'Spremanje…' : 'Objavi oglas'}</button>
        </form>}
    </main>;
}

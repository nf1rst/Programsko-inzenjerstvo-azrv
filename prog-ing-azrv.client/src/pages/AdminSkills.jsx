import { useEffect, useState } from 'react';
import './AdminSkills.css';

async function request(path, options = {}) {
    const response = await fetch(path, { credentials: 'include', ...options });
    if (!response.ok) {
        if (response.status === 401) throw new Error('Prijava je istekla. Prijavi se ponovno.');
        if (response.status === 403) throw new Error('Samo administrator može izvršiti ovu radnju.');
        if (response.status === 409) throw new Error('Takav unos već postoji.');
        throw new Error('Zahtjev nije uspio. Provjeri podatke i pokušaj ponovno.');
    }
    if (response.status === 204 && !response.redirected) return null;
    if (response.redirected || !response.headers.get('content-type')?.includes('application/json')) {
        if (options.method === 'POST' && response.status === 201 && !response.redirected) return null;
        throw new Error('Nije dobiven očekivani odgovor poslužitelja. Provjeri prijavu.');
    }
    return response.json();
}
const post = (path, data) => request(path, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) });

export default function AdminSkills({ onBack }) {
    const [categories, setCategories] = useState([]);
    const [skills, setSkills] = useState([]);
    const [categoryName, setCategoryName] = useState('');
    const [skillName, setSkillName] = useState('');
    const [categoryId, setCategoryId] = useState('');
    const [loading, setLoading] = useState(true);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');
    const [message, setMessage] = useState('');

    async function refresh() {
        const [categoryData, skillData] = await Promise.all([request('/api/SkillCategory/all'), request('/api/Skill/all')]);
        if (!Array.isArray(categoryData) || !Array.isArray(skillData)) throw new Error('Poslužitelj je vratio neočekivane podatke.');
        setCategories(categoryData); setSkills(skillData);
    }
    useEffect(() => { refresh().catch(e => setError(e.message)).finally(() => setLoading(false)); }, []);
    async function saveCategory(e) {
        e.preventDefault(); const name = categoryName.trim(); setError(''); setMessage('');
        if (!name) { setError('Upiši naziv kategorije.'); return; }
        if (categories.some(c => c.name.trim().toLocaleLowerCase('hr') === name.toLocaleLowerCase('hr'))) { setError('Kategorija s tim nazivom već postoji.'); return; }
        setBusy(true);
        try {
            await post('/api/SkillCategory/create', { name });
            setCategoryName(''); setMessage('Kategorija je dodana.');
            try { await refresh(); } catch { setError('Kategorija je dodana, ali popis nije osvježen.'); }
        } catch (e) { setError(e.message); } finally { setBusy(false); }
    }
    async function saveSkill(e) {
        e.preventDefault(); const name = skillName.trim(); setError(''); setMessage('');
        if (!name || !categoryId) { setError('Upiši naziv vještine i odaberi kategoriju.'); return; }
        setBusy(true);
        try {
            await post('/api/Skill/create', { name, skillCategoryId: Number(categoryId) });
            setSkillName(''); setMessage('Vještina je dodana.');
            try { await refresh(); } catch { setError('Vještina je dodana, ali popis nije osvježen.'); }
        } catch (e) { setError(e.message); } finally { setBusy(false); }
    }
    async function removeItem(kind, item) {
        if (!window.confirm(`Želiš li izbrisati ${kind === 'category' ? 'kategoriju' : 'vještinu'} „${item.name}”?`)) return;
        setBusy(true); setError(''); setMessage('');
        const path = kind === 'category' ? '/api/SkillCategory/delete' : '/api/Skill/delete';
        try {
            await request(`${path}?id=${encodeURIComponent(item.id)}`, { method: 'DELETE' });
            setMessage(kind === 'category' ? 'Kategorija je izbrisana.' : 'Vještina je izbrisana.');
            try { await refresh(); } catch { setError('Brisanje je uspjelo, ali popis nije osvježen.'); }
        } catch (e) { setError(e.message); } finally { setBusy(false); }
    }
    return <main className="admin-skills">
        <header className="admin-skills__header"><button type="button" onClick={onBack}>Nazad</button><span>Admin</span></header>
        <div className="admin-skills__content">
            <h1>Upravljanje vještinama</h1>
            <p>Dodaj kategorije i vještine dostupne korisnicima.</p>
            {error && <p className="admin-skills__error" role="alert">{error}</p>}
            {message && <p className="admin-skills__success" role="status">{message}</p>}
            <div className="admin-skills__forms">
                <form onSubmit={saveCategory} className="admin-skills__panel">
                    <h2>Nova kategorija</h2><label htmlFor="category-name">Naziv kategorije</label>
                    <input id="category-name" maxLength={100} value={categoryName} onChange={e => setCategoryName(e.target.value)} placeholder="Npr. Edukacija" />
                    <button className="admin-skills__submit" disabled={busy || loading}>Dodaj kategoriju</button>
                </form>
                <form onSubmit={saveSkill} className="admin-skills__panel">
                    <h2>Nova vještina</h2><label htmlFor="skill-name">Naziv vještine</label>
                    <input id="skill-name" value={skillName} onChange={e => setSkillName(e.target.value)} placeholder="Npr. Matematika" />
                    <label htmlFor="skill-category">Kategorija</label>
                    <select id="skill-category" value={categoryId} onChange={e => setCategoryId(e.target.value)}>
                        <option value="">Odaberi kategoriju</option>{categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
                    </select>
                    <button className="admin-skills__submit" disabled={busy || loading || categories.length === 0}>Dodaj vještinu</button>
                    {!loading && categories.length === 0 && <p>Najprije dodaj kategoriju.</p>}
                </form>
            </div>
            <div className="admin-skills__forms">
                <section className="admin-skills__panel"><h2>Kategorije</h2>{loading ? <p>Učitavanje…</p> : categories.length ? <ul>{categories.map(c => <li key={c.id}><span>{c.name}</span><button type="button" className="admin-skills__delete" disabled={busy} onClick={() => removeItem('category', c)} aria-label={`Izbriši kategoriju ${c.name}`}>Izbriši</button></li>)}</ul> : <p>Nema kategorija.</p>}</section>
                <section className="admin-skills__panel"><h2>Vještine</h2>{loading ? <p>Učitavanje…</p> : skills.length ? <ul>{skills.map(s => <li key={s.id}><span>{s.name} <small>{s.categoryName}</small></span><button type="button" className="admin-skills__delete" disabled={busy} onClick={() => removeItem('skill', s)} aria-label={`Izbriši vještinu ${s.name}`}>Izbriši</button></li>)}</ul> : <p>Nema vještina.</p>}</section>
            </div>
        </div>
    </main>;
}

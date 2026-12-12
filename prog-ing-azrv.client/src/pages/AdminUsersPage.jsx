import { useState } from 'react';
import './AdminUsers.css';
import { adminService } from '../services/adminService.js';
import { useAsync } from '../hooks/useAsync.js';

const OFFER = 2;
const LEVELS = { 1: 'Početnik', 2: 'Srednji', 3: 'Pro' };

const initials = name => name.split('@')[0].split('.').map(p => p[0]).join('').slice(0, 2).toUpperCase();
const skillCount = n => n === 0 ? 'Nema vještina' : n >= 2 && n <= 4 ? `${n} vještine` : `${n} vještina`;

export default function AdminUsersPage({ adminEmail, onProfile, onLogout }) {
    const { data: users, error, loading } = useAsync(adminService.getUsers);
    const [query, setQuery] = useState('');

    const all = users ?? [];
    const skills = all.flatMap(u => u.skills);
    const q = query.trim().toLowerCase();
    const visible = all.filter(u =>
        [u.userName, ...u.skills.map(s => s.skillName)].some(v => v.toLowerCase().includes(q)));

    const stats = [
        ['Korisnika', all.length, '#fff'],
        ['Ponuđenih vještina', skills.filter(s => s.status === OFFER).length, '#ffc900'],
        ['Traženih vještina', skills.filter(s => s.status !== OFFER).length, '#ff8c24']
    ];

    return <main className="admin-page">
        <header className="admin-header">
            <div>
                <h1>Pregled korisnika</h1>
                <p>Svi registrirani korisnici i njihove vještine</p>
            </div>
            <div className="admin-actions">
                <button type="button" className="admin-chip" onClick={onProfile}>
                    <span>{initials(adminEmail)[0]}</span>{adminEmail}
                </button>
                <button type="button" className="admin-logout" onClick={onLogout}>Odjava</button>
            </div>
        </header>

        <section className="admin-stats">
            {stats.map(([label, value, color]) => <div key={label} className="admin-stat">
                <span><i style={{ background: color }} />{label}</span>
                <strong>{value}</strong>
            </div>)}
        </section>

        <div className="admin-toolbar">
            <input className="admin-search" type="search" placeholder="Pretraži..."
                value={query} onChange={e => setQuery(e.target.value)} />
            <div className="admin-legend">
                <span><i className="offer" />Nudi</span>
                <span><i className="want" />Želi naučiti</span>
            </div>
        </div>

        {loading && <p className="admin-message">Učitavanje…</p>}
        {error && <p className="admin-message admin-error">{error}</p>}
        {users && <div className="admin-table-wrap">
            <table className="admin-table">
                <thead><tr><th>Korisnik</th><th>Bio</th><th>Vještine</th></tr></thead>
                <tbody>{visible.map(u => <tr key={u.id}>
                    <td>
                        <div className="admin-user">
                            <span className="admin-avatar">{initials(u.userName)}</span>
                            <div><strong>{u.userName}</strong><small>{skillCount(u.skills.length)}</small></div>
                        </div>
                    </td>
                    <td className={u.bio ? 'admin-bio' : 'admin-bio admin-muted'}>{u.bio || 'Korisnik još nije dodao opis.'}</td>
                    <td>
                        <ul className="admin-pills">{u.skills.map((s, i) =>
                            <li key={i} className={s.status === OFFER ? 'offer' : 'want'}>{s.skillName} · {LEVELS[s.level]}</li>)}
                        </ul>
                    </td>
                </tr>)}</tbody>
            </table>
        </div>}
    </main>;
}

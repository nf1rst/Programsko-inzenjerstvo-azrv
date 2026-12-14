import { useState } from 'react';
import './Review.css';
import { meetingService } from '../services/meetingService.js';
import { reviewService } from '../services/reviewService.js';
import { useAsync } from '../hooks/useAsync.js';

const GRADES = ['Loše', 'Može bolje', 'Dobro', 'Vrlo dobro', 'Odlično'];

export default function ReviewPage({ onBack }) {
    const { data: meetings, error, loading } = useAsync(meetingService.getMine);
    const [finished, setFinished] = useState([]);
    const [reviewed, setReviewed] = useState([]);
    const [selected, setSelected] = useState(null);
    const [grade, setGrade] = useState(0);
    const [text, setText] = useState('');
    const [message, setMessage] = useState('');
    const [busy, setBusy] = useState(false);

    const isDone = m => m.meetingStatus === 'Done' || finished.includes(m.id);

    function open(m) {
        setSelected(m);
        setGrade(0);
        setText('');
        setMessage('');
    }

    async function finish(m) {
        setBusy(true);
        setMessage('');
        try {
            await meetingService.finish(m.id);
            setFinished([...finished, m.id]);
        } catch (e) {
            setMessage(e.message);
        } finally {
            setBusy(false);
        }
    }

    async function submit(e) {
        e.preventDefault();
        setBusy(true);
        setMessage('');
        try {
            await reviewService.create({ meetingId: selected.id, grade, description: text.trim() || null });
            setReviewed([...reviewed, selected.id]);
            setSelected(null);
            setMessage('Hvala! Recenzija je spremljena.');
        } catch (err) {
            if (err.status === 409) setReviewed([...reviewed, selected.id]);
            setMessage(err.status === 409 ? 'Ovaj termin si već ocijenio.' : err.message);
        } finally {
            setBusy(false);
        }
    }

    return (
        <main className="review-page">
            <header className="review-header">
                <div>
                    <h1>Moji termini</h1>
                    <p>Ocijeni osobu s kojom si odradio termin.</p>
                </div>
                <button className="review-back" onClick={onBack}>Natrag</button>
            </header>

            {message && <p className="review-message">{message}</p>}
            {loading && <p className="review-muted">Učitavanje…</p>}
            {error && <p className="review-message">{error}</p>}
            {meetings?.length === 0 && <p className="review-muted">Još nemaš dogovorenih termina.</p>}

            <ul className="review-list">
                {meetings?.map(m => (
                    <li key={m.id} className="review-card">
                        <div>
                            <strong>{m.skillName}</strong>
                            <small>{m.ownerName} · {m.requesterName} · {new Date(m.createdAt).toLocaleDateString('hr-HR')}</small>
                        </div>
                        {reviewed.includes(m.id)
                            ? <span className="review-badge">Ocijenjeno ✓</span>
                            : isDone(m)
                                ? <button className="review-primary" onClick={() => open(m)}>Ocijeni</button>
                                : <button className="review-secondary" disabled={busy} onClick={() => finish(m)}>Označi kao završen</button>}
                    </li>
                ))}
            </ul>

            {selected && (
                <form className="review-form" onSubmit={submit}>
                    <h2>Ocijeni termin: {selected.skillName}</h2>
                    <div className="review-stars">
                        {[1, 2, 3, 4, 5].map(n => (
                            <button type="button" key={n} className={n <= grade ? 'on' : ''}
                                aria-label={`Ocjena ${n}`} onClick={() => setGrade(n)}>★</button>
                        ))}
                        <span>{grade ? GRADES[grade - 1] : 'Odaberi ocjenu'}</span>
                    </div>
                    <textarea maxLength={500} rows={4} placeholder="Napiši recenziju (nije obavezno)"
                        value={text} onChange={e => setText(e.target.value)} />
                    <small className="review-muted">{text.length}/500</small>
                    <div className="review-actions">
                        <button type="button" className="review-secondary" onClick={() => setSelected(null)}>Odustani</button>
                        <button className="review-primary" disabled={!grade || busy}>Pošalji recenziju</button>
                    </div>
                </form>
            )}
        </main>
    );
}

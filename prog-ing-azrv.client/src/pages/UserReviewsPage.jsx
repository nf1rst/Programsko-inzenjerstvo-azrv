import { useCallback, useState } from 'react';
import './Review.css';
import { reviewService } from '../services/reviewService.js';
import { useAsync } from '../hooks/useAsync.js';
import { toReviewView } from '../utils/reviewAdapter.js';
import { REVIEW_SORTS } from '../utils/reviewSorts.js';

export default function UserReviewsPage({ userId, userName, onBack }) {
    const loader = useCallback(() => reviewService.getAboutUser(userId), [userId]);
    const { data, error, loading } = useAsync(loader);
    const [sortBy, setSortBy] = useState('newest');

    const reviews = (data ?? []).map(toReviewView).sort(REVIEW_SORTS[sortBy].compare);
    const average = reviews.length ? (reviews.reduce((sum, r) => sum + r.grade, 0) / reviews.length).toFixed(1) : null;

    return (
        <main className="review-page">
            <header className="review-header">
                <div>
                    <h1>Recenzije</h1>
                    <p>{userName}</p>
                </div>
                <button className="review-back" onClick={onBack}>Natrag</button>
            </header>

            <div className="review-summary">
                <strong>{average ?? '–'}</strong>
                <span>★ prosjek · {reviews.length} recenzija</span>
                <select className="review-sort" value={sortBy} onChange={e => setSortBy(e.target.value)}>
                    {Object.entries(REVIEW_SORTS).map(([key, s]) => <option key={key} value={key}>{s.label}</option>)}
                </select>
            </div>

            {loading && <p className="review-muted">Učitavanje…</p>}
            {error && <p className="review-message">{error}</p>}
            {data?.length === 0 && <p className="review-muted">Ovaj korisnik još nema recenzija.</p>}

            <ul className="review-list">
                {reviews.map(r => (
                    <li key={r.id} className="review-card review-item">
                        <div className="review-item-top">
                            <strong>{r.author}</strong>
                            <span className="review-item-stars">{r.stars}</span>
                        </div>
                        <p>{r.text}</p>
                        <small>{r.date}</small>
                    </li>
                ))}
            </ul>
        </main>
    );
}

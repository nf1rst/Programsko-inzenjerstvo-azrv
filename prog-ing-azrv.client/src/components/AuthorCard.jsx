import Avatar from './Avatar.jsx';

export default function AuthorCard({ userName, onReviews }) {
    return <section className="ads-author-card">
        <span className="ads-author-label">Objavio</span>
        <Avatar name={userName} />
        <strong>{userName}</strong>
        {onReviews && <button type="button" className="ads-author-reviews" onClick={onReviews}>Recenzije</button>}
    </section>;
}

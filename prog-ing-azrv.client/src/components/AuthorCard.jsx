import Avatar from './Avatar.jsx';

export default function AuthorCard({ userName }) {
    return <section className="ads-author-card">
        <span className="ads-author-label">Objavio</span>
        <Avatar name={userName} />
        <strong>{userName}</strong>
    </section>;
}

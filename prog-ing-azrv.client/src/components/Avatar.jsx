export default function Avatar({ name }) {
    return <span className="ads-avatar" aria-hidden="true">{(name || '?')[0].toUpperCase()}</span>;
}

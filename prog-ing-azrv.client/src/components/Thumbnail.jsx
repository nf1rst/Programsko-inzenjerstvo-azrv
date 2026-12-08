// Backend još nema slike oglasa pa se prikazuje početno slovo vještine.
export default function Thumbnail({ name, large = false }) {
    return <div className={`ads-thumb${large ? ' ads-thumb-large' : ''}`} aria-hidden="true">
        {(name || '?')[0].toUpperCase()}
    </div>;
}

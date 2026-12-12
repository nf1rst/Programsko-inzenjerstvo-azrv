export default function AdFilters({ query, onQueryChange, category, categories, onCategoryChange }) {
    return <div className="ads-filters">
        <input
            className="ads-search"
            type="search"
            placeholder="traži..."
            aria-label="Pretraži oglase"
            value={query}
            onChange={e => onQueryChange(e.target.value)}
        />
        <select
            className="ads-category"
            aria-label="Kategorija"
            value={category}
            onChange={e => onCategoryChange(e.target.value)}
        >
            <option value="">Kategorija</option>
            {categories.map(name => <option key={name} value={name}>{name}</option>)}
        </select>
    </div>;
}

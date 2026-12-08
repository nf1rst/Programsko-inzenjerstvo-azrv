export default function TopBar({ title, onBack, onLogout }) {
    return <header className="ads-topbar">
        <div className="ads-topbar-side">
            {onBack && <button type="button" className="ads-back" onClick={onBack}>Nazad</button>}
        </div>
        <h1>{title}</h1>
        <div className="ads-topbar-side ads-topbar-right">
            <button type="button" className="ads-logout" onClick={onLogout}>Odjava</button>
            <span className="ads-more" aria-hidden="true">•••</span>
        </div>
    </header>;
}

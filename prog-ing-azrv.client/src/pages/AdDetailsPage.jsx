import './Ads.css';
import AuthorCard from '../components/AuthorCard.jsx';
import Pill from '../components/Pill.jsx';
import RequestMeetingButton from '../components/RequestMeetingButton.jsx';
import Thumbnail from '../components/Thumbnail.jsx';
import TopBar from '../components/TopBar.jsx';
import { useAd } from '../hooks/useAds.js';
import { useCurrentUser } from '../hooks/useCurrentUser.js';
import { formatDate, formatMode } from '../utils/adFormat.js';

export default function AdDetailsPage({ adId, onBack, onLogout, onOpenReviews }) {
    const { data: ad, error, loading } = useAd(adId);
    const me = useCurrentUser();

    return <main className="ads-page">
        <TopBar title="Detalji oglasa" onBack={onBack} onLogout={onLogout} />
        {loading && <p className="ads-message">Učitavanje oglasa…</p>}
        {error && <p className="ads-message ads-error" role="alert">{error}</p>}
        {ad && <div className="ads-details">
            <Thumbnail name={ad.skillName} large />
            <div className="ads-details-main">
                <section className="ads-details-card">
                    <h2>{ad.skillName}</h2>
                    <div className="ads-details-tags">
                        {ad.categoryName && <Pill>{ad.categoryName}</Pill>}
                        <Pill variant="orange">{formatMode(ad.mode)}</Pill>
                    </div>
                    <p className="ads-details-description">{ad.description || 'Bez opisa.'}</p>
                    <dl className="ads-details-meta">
                        {ad.location && <><dt>Lokacija</dt><dd>{ad.location}</dd></>}
                        <dt>Objavljeno</dt><dd>{formatDate(ad.createdAt)}</dd>
                    </dl>
                </section>
                <AuthorCard userName={ad.userName} onReviews={() => onOpenReviews(ad.userId, ad.userName)} />
                <RequestMeetingButton adId={ad.id} isOwnAd={me?.userName === ad.userName} />
            </div>
        </div>}
    </main>;
}

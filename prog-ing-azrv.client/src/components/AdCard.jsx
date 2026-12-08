import Avatar from './Avatar.jsx';
import Pill from './Pill.jsx';
import Thumbnail from './Thumbnail.jsx';

// Cijela kartica je klikabilna; gumb "Detalji" je njezina tipkovnički dostupna kopija.
export default function AdCard({ ad, onOpen }) {
    return <li className="ads-card" onClick={() => onOpen(ad.id)}>
        <Thumbnail name={ad.skillName} />
        <strong className="ads-card-title">{ad.skillName}</strong>
        <p className="ads-card-description">{ad.description || 'Bez opisa.'}</p>
        <div className="ads-card-category">{ad.categoryName && <Pill>{ad.categoryName}</Pill>}</div>
        <div className="ads-card-author"><Avatar name={ad.userName} /><span>{ad.userName}</span></div>
        <button type="button" className="ads-detail-button">Detalji</button>
    </li>;
}

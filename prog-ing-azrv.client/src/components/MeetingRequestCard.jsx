import Thumbnail from './Thumbnail.jsx';
import { formatDate, formatMode } from '../utils/adFormat.js';
import { formatStatus, isPending, statusVariant } from '../utils/meetingFormat.js';

// Jedna kartica zahtjeva. `counterpartLabel` i `counterpart` razlikuju primljene
// (pošiljatelj) od poslanih (vlasnik oglasa); gumbi postoje samo za primljene.
export default function MeetingRequestCard({ request, counterpartLabel, counterpart, busy, onAccept, onDecline }) {
    const actionable = Boolean(onAccept) && isPending(request.status);

    return <li className="ads-req-card">
        <Thumbnail name={request.skillName} />
        <div className="ads-req-main">
            <strong className="ads-req-title">{request.skillName}</strong>
            <span className="ads-req-meta">
                {counterpartLabel}: {counterpart || 'Nepoznat korisnik'} · {formatMode(request.mode)} · {formatDate(request.createdAt)}
            </span>
        </div>
        <span className={`ads-req-status ads-req-status-${statusVariant(request.status)}`}>
            {formatStatus(request.status)}
        </span>
        {actionable && <div className="ads-req-actions">
            <button type="button" className="ads-req-accept" disabled={busy} onClick={() => onAccept(request)}>Prihvati</button>
            <button type="button" className="ads-req-decline" disabled={busy} onClick={() => onDecline(request)}>Odbij</button>
        </div>}
    </li>;
}

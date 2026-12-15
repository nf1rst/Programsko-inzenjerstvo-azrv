import { useState } from 'react';
import './Ads.css';
import MeetingRequestCard from '../components/MeetingRequestCard.jsx';
import TopBar from '../components/TopBar.jsx';
import { useReceivedRequests, useSentRequests } from '../hooks/useMeetingRequests.js';
import { meetingService } from '../services/meetingService.js';

const RESPONSE_MESSAGES = {
    accept: 'Zahtjev je prihvaćen. Termin je dogovoren – vidljiv je pod „Moji termini”.',
    decline: 'Zahtjev je odbijen.'
};

function RequestList({ state, emptyText, counterpartLabel, counterpartOf, busy, onAccept, onDecline }) {
    const { data, error, loading } = state;

    if (loading) return <p className="ads-message">Učitavanje zahtjeva…</p>;
    if (error) return <p className="ads-message ads-error" role="alert">{error}</p>;
    if (!data?.length) return <p className="ads-message">{emptyText}</p>;

    return <ul className="ads-list">
        {data.map(request => <MeetingRequestCard
            key={request.id}
            request={request}
            counterpartLabel={counterpartLabel}
            counterpart={counterpartOf(request)}
            busy={busy}
            onAccept={onAccept}
            onDecline={onDecline} />)}
    </ul>;
}

function ReceivedTab({ busy, onRespond }) {
    const state = useReceivedRequests();
    return <RequestList
        state={state}
        emptyText="Nemaš primljenih zahtjeva."
        counterpartLabel="Pošiljatelj"
        counterpartOf={request => request.requesterName}
        busy={busy}
        onAccept={request => onRespond(request, 'accept')}
        onDecline={request => onRespond(request, 'decline')} />;
}

function SentTab() {
    const state = useSentRequests();
    return <RequestList
        state={state}
        emptyText="Još nisi poslao nijedan zahtjev."
        counterpartLabel="Vlasnik oglasa"
        counterpartOf={request => request.ownerName} />;
}

export default function MeetingRequestsPage({ onBack, onLogout }) {
    const [tab, setTab] = useState('received');
    const [reloadKey, setReloadKey] = useState(0);
    const [busy, setBusy] = useState(false);
    const [message, setMessage] = useState('');
    const [failed, setFailed] = useState(false);

    function switchTab(next) {
        setTab(next);
        setMessage('');
        setFailed(false);
    }

    // Nakon odgovora lista se ponovno dohvaća promjenom `key`-a (obrazac iz useAsync).
    async function respond(request, action) {
        setBusy(true);
        setMessage('');
        setFailed(false);
        try {
            await meetingService[action](request.id);
            setMessage(RESPONSE_MESSAGES[action]);
        } catch (e) {
            setFailed(true);
            setMessage(e.status === 409 ? 'Na ovaj zahtjev već je odgovoreno.' : e.message);
        } finally {
            setBusy(false);
            setReloadKey(key => key + 1);
        }
    }

    return <main className="ads-page">
        <TopBar title="Zahtjevi za sastanak" onBack={onBack} onLogout={onLogout} />

        <div className="ads-tabs" role="tablist">
            <button type="button" role="tab" aria-selected={tab === 'received'}
                className={`ads-tab${tab === 'received' ? ' ads-tab-active' : ''}`}
                onClick={() => switchTab('received')}>Primljeni</button>
            <button type="button" role="tab" aria-selected={tab === 'sent'}
                className={`ads-tab${tab === 'sent' ? ' ads-tab-active' : ''}`}
                onClick={() => switchTab('sent')}>Poslani</button>
        </div>

        {message && <p className={`ads-req-message${failed ? ' ads-error' : ''}`} role="status">{message}</p>}

        {tab === 'received'
            ? <ReceivedTab key={`received-${reloadKey}`} busy={busy} onRespond={respond} />
            : <SentTab key={`sent-${reloadKey}`} />}
    </main>;
}

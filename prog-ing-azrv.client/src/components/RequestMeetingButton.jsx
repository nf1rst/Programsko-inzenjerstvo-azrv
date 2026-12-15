import { useState } from 'react';
import { meetingService } from '../services/meetingService.js';

// Backend već provodi pravila (aktivan oglas, jedan pending zahtjev), pa se
// ovdje samo prevodi njegov odgovor u poruku na hrvatskom.
const MESSAGES = {
    409: 'Već si poslao zahtjev za ovaj oglas.',
    400: 'Ovaj oglas više nije aktivan.'
};

export default function RequestMeetingButton({ adId, isOwnAd }) {
    const [sent, setSent] = useState(false);
    const [busy, setBusy] = useState(false);
    const [message, setMessage] = useState('');
    const [failed, setFailed] = useState(false);

    async function send() {
        setBusy(true);
        setMessage('');
        setFailed(false);
        try {
            await meetingService.createRequest(adId);
            setSent(true);
            setMessage('Zahtjev je poslan. Vlasnik oglasa mora ga odobriti.');
        } catch (e) {
            if (e.status === 409) setSent(true);
            setFailed(e.status !== 409);
            setMessage(MESSAGES[e.status] ?? e.message);
        } finally {
            setBusy(false);
        }
    }

    if (isOwnAd) return <p className="ads-request-note">Ovo je tvoj oglas.</p>;

    return <section className="ads-request">
        {sent
            ? <span className="ads-request-badge">Zahtjev poslan ✓</span>
            : <button type="button" className="ads-request-button" disabled={busy} onClick={send}>
                {busy ? 'Slanje…' : 'Pošalji zahtjev za sastanak'}
            </button>}
        {message && <p className={`ads-request-message${failed ? ' ads-request-error' : ''}`} role="status">{message}</p>}
    </section>;
}

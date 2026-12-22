import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AdDetailsPage from '../pages/AdDetailsPage.jsx';
import RequestMeetingButton from '../components/RequestMeetingButton.jsx';
import { mockApi, respond } from './mockApi.js';

const send = { name: 'Pošalji zahtjev za sastanak' };
const ad = { id: 42, userName: 'Ana', skillName: 'Šah', mode: 'Remote' };

describe('Slanje zahtjeva za sastanak', () => {
    it('na vlastitom oglasu prikazuje obavijest i skriva gumb za slanje', async () => {
        mockApi({
            'GET /api/advertisement/42': () => Response.json(ad),
            'GET /api/profile': () => Response.json({ userName: 'Ana' })
        });
        render(<AdDetailsPage adId={42} />);

        expect(await screen.findByText('Ovo je tvoj oglas.')).toBeVisible();
        expect(screen.queryByRole('button', send)).not.toBeInTheDocument();
    });

    it('šalje ID tuđeg oglasa samo jednom i čeka potvrdu poslužitelja', async () => {
        const user = userEvent.setup();
        let finish;
        const pending = new Promise(resolve => { finish = resolve; });
        const create = vi.fn(() => pending);
        mockApi({
            'GET /api/advertisement/42': () => Response.json(ad),
            'GET /api/profile': () => Response.json({ userName: 'Marko' }),
            'POST /api/meeting/request': create
        });
        render(<AdDetailsPage adId={42} />);

        await user.click(await screen.findByRole('button', send));
        const sending = screen.getByRole('button', { name: /Slanje/ });
        expect(sending).toBeDisabled();
        await user.click(sending);
        expect(create).toHaveBeenCalledExactlyOnceWith({ adId: 42 });

        finish(new Response(null, { status: 201 }));
        expect(await screen.findByRole('status')).toHaveTextContent('Zahtjev je poslan.');
        expect(screen.queryByRole('button', send)).not.toBeInTheDocument();
    });

    it('kod duplikata prikazuje objašnjenje i ne nudi novo slanje', async () => {
        const user = userEvent.setup();
        mockApi({ 'POST /api/meeting/request': respond(409) });
        render(<RequestMeetingButton adId={42} isOwnAd={false} />);

        await user.click(screen.getByRole('button', send));

        expect(await screen.findByRole('status')).toHaveTextContent('Već si poslao zahtjev za ovaj oglas.');
        expect(screen.queryByRole('button', send)).not.toBeInTheDocument();
    });

    it.each([
        [400, 'Ovaj oglas više nije aktivan.'],
        [401, 'Prijava je istekla. Prijavi se ponovno.']
    ])('kod pogreške %i objašnjava zašto zahtjev nije poslan', async (code, message) => {
        const user = userEvent.setup();
        mockApi({ 'POST /api/meeting/request': respond(code) });
        render(<RequestMeetingButton adId={42} isOwnAd={false} />);

        await user.click(screen.getByRole('button', send));

        expect(await screen.findByRole('status')).toHaveTextContent(message);
        expect(screen.queryByText(/Zahtjev poslan/)).not.toBeInTheDocument();
    });
});

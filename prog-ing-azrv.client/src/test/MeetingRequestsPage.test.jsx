import { describe, expect, it, vi } from 'vitest';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import MeetingRequestsPage from '../pages/MeetingRequestsPage.jsx';
import { jsonSequence, mockApi, respond } from './mockApi.js';

const request = {
    id: 17, adId: 42, skillName: 'Šah', mode: 'Remote', status: 'Pending',
    requesterName: 'Marko', ownerName: 'Ana', createdAt: '2026-12-10T12:00:00Z'
};
const received = 'GET /api/meeting/requests/received';
const sent = 'GET /api/meeting/requests/sent';

describe('Zahtjevi za sastanak', () => {
    it('razlikuje prazne popise primljenih i poslanih zahtjeva', async () => {
        const user = userEvent.setup();
        mockApi({ [received]: () => Response.json([]), [sent]: () => Response.json([]) });
        render(<MeetingRequestsPage />);

        expect(await screen.findByText('Nemaš primljenih zahtjeva.')).toBeVisible();
        await user.click(screen.getByRole('tab', { name: 'Poslani' }));

        expect(await screen.findByText('Još nisi poslao nijedan zahtjev.')).toBeVisible();
        expect(screen.getByRole('tab', { name: 'Poslani', selected: true })).toBeVisible();
    });

    it('omogućuje odgovor samo na primljeni zahtjev i razlikuje pošiljatelja od vlasnika', async () => {
        const user = userEvent.setup();
        const outgoing = { ...request, id: 18, adId: 67, skillName: 'Gitara', ownerName: 'Iva', requesterName: 'Ana' };
        mockApi({
            [received]: () => Response.json([request]),
            [sent]: () => Response.json([outgoing])
        });
        render(<MeetingRequestsPage />);

        const inbox = within(await screen.findByRole('listitem'));
        expect(inbox.getByText('Šah')).toBeVisible();
        expect(inbox.getByText(/Pošiljatelj: Marko/)).toBeVisible();
        expect(inbox.getByRole('button', { name: 'Prihvati' })).toBeEnabled();
        expect(inbox.getByRole('button', { name: 'Odbij' })).toBeEnabled();

        await user.click(screen.getByRole('tab', { name: 'Poslani' }));

        const outbox = within(await screen.findByRole('listitem'));
        expect(outbox.getByText('Gitara')).toBeVisible();
        expect(outbox.getByText(/Vlasnik oglasa: Iva/)).toBeVisible();
        expect(outbox.getByText('Na čekanju')).toBeVisible();
        expect(outbox.queryByRole('button')).not.toBeInTheDocument();
    });

    it.each([
        ['Prihvati', 'accept', 'Accepted', 'Prihvaćen', 'Zahtjev je prihvaćen.'],
        ['Odbij', 'decline', 'Declined', 'Odbijen', 'Zahtjev je odbijen.']
    ])('nakon klika na „%s” šalje odgovor za odabrani zahtjev i osvježava popis',
        async (button, action, status, label, message) => {
            const user = userEvent.setup();
            const respondToRequest = vi.fn(respond(204));
            const load = jsonSequence([request], [{ ...request, status }]);
            mockApi({
                [received]: load,
                [`POST /api/meeting/requests/17/${action}`]: respondToRequest
            });
            render(<MeetingRequestsPage />);

            await user.click(await screen.findByRole('button', { name: button }));

            expect(respondToRequest).toHaveBeenCalledTimes(1);
            expect(await screen.findByRole('status')).toHaveTextContent(message);
            expect(await screen.findByText(label)).toBeVisible();
            expect(load).toHaveBeenCalledTimes(2);
            expect(screen.queryByRole('button', { name: /Prihvati|Odbij/ })).not.toBeInTheDocument();
        });

    it('nakon sukoba 409 prikazuje stvarni status iz osvježenog popisa', async () => {
        const user = userEvent.setup();
        mockApi({
            [received]: jsonSequence([request], [{ ...request, status: 'Declined' }]),
            'POST /api/meeting/requests/17/accept': respond(409)
        });
        render(<MeetingRequestsPage />);

        await user.click(await screen.findByRole('button', { name: 'Prihvati' }));

        expect(await screen.findByRole('status')).toHaveTextContent('Na ovaj zahtjev već je odgovoreno.');
        expect(await screen.findByText('Odbijen')).toBeVisible();
        expect(screen.queryByRole('button', { name: /Prihvati|Odbij/ })).not.toBeInTheDocument();
    });

    it('prikazuje pogrešku dohvata umjesto praznog popisa', async () => {
        mockApi({ [received]: respond(403) });
        render(<MeetingRequestsPage />);

        expect(await screen.findByRole('alert')).toHaveTextContent('Nemaš pravo pristupa');
        expect(screen.queryByText('Nemaš primljenih zahtjeva.')).not.toBeInTheDocument();
    });
});

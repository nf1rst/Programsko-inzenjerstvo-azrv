import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import ReviewPage from '../pages/ReviewPage.jsx';
import { mockApi, respond } from './mockApi.js';

const mine = 'GET /api/meeting/mine';
const create = 'POST /api/meetingReview/create';
const meeting = { id: 5, skillName: 'Gitara', ownerName: 'Ana', requesterName: 'Marko', meetingStatus: 'Done', createdAt: '2026-12-10T12:00:00Z' };
const active = { ...meeting, id: 6, skillName: 'Šah', meetingStatus: 'Active' };

async function openForm(user) {
    await user.click(await screen.findByRole('button', { name: 'Ocijeni' }));
}

describe('Moji termini i recenziranje', () => {
    it('prikazuje termine s odgovarajućom radnjom za svaki status', async () => {
        mockApi({ [mine]: () => Response.json([meeting, active]) });
        render(<ReviewPage onBack={() => {}} />);

        expect(await screen.findByText('Gitara')).toBeVisible();
        expect(screen.getAllByText(/Ana · Marko/)).toHaveLength(2);
        expect(screen.getByRole('button', { name: 'Ocijeni' })).toBeEnabled();
        expect(screen.getByRole('button', { name: 'Označi kao završen' })).toBeEnabled();
    });

    it('prikazuje poruku kad korisnik nema termina', async () => {
        mockApi({ [mine]: () => Response.json([]) });
        render(<ReviewPage onBack={() => {}} />);

        expect(await screen.findByText('Još nemaš dogovorenih termina.')).toBeVisible();
    });

    it('označava aktivni termin završenim i nudi ocjenjivanje', async () => {
        const user = userEvent.setup();
        const finish = vi.fn(respond(204));
        mockApi({ [mine]: () => Response.json([active]), 'POST /api/meeting/6/finish': finish });
        render(<ReviewPage onBack={() => {}} />);

        await user.click(await screen.findByRole('button', { name: 'Označi kao završen' }));

        expect(finish).toHaveBeenCalledTimes(1);
        expect(await screen.findByRole('button', { name: 'Ocijeni' })).toBeVisible();
        expect(screen.queryByRole('button', { name: 'Označi kao završen' })).not.toBeInTheDocument();
    });

    it('ne dopušta slanje bez ocjene i prikazuje opis odabrane ocjene', async () => {
        const user = userEvent.setup();
        mockApi({ [mine]: () => Response.json([meeting]) });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);

        expect(screen.getByText('Ocijeni termin: Gitara')).toBeVisible();
        expect(screen.getByRole('button', { name: 'Pošalji recenziju' })).toBeDisabled();

        await user.click(screen.getByRole('button', { name: 'Ocjena 4' }));

        expect(screen.getByText('Vrlo dobro')).toBeVisible();
        expect(screen.getByRole('button', { name: 'Pošalji recenziju' })).toBeEnabled();
    });

    it('šalje ocjenu i tekst za odabrani termin', async () => {
        const user = userEvent.setup();
        const send = vi.fn(respond(201));
        mockApi({ [mine]: () => Response.json([meeting]), [create]: send });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);
        await user.click(screen.getByRole('button', { name: 'Ocjena 5' }));
        await user.type(screen.getByPlaceholderText('Napiši recenziju (nije obavezno)'), '  Super  ');
        expect(screen.getByText('9/500')).toBeVisible();
        await user.click(screen.getByRole('button', { name: 'Pošalji recenziju' }));

        expect(send).toHaveBeenCalledWith({ meetingId: 5, grade: 5, description: 'Super' });
        expect(await screen.findByText('Hvala! Recenzija je spremljena.')).toBeVisible();
        expect(screen.getByText('Ocijenjeno ✓')).toBeVisible();
        expect(screen.queryByRole('button', { name: 'Ocijeni' })).not.toBeInTheDocument();
    });

    it('prazan tekst šalje kao null', async () => {
        const user = userEvent.setup();
        const send = vi.fn(respond(201));
        mockApi({ [mine]: () => Response.json([meeting]), [create]: send });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);
        await user.click(screen.getByRole('button', { name: 'Ocjena 3' }));
        await user.click(screen.getByRole('button', { name: 'Pošalji recenziju' }));

        expect(send).toHaveBeenCalledWith({ meetingId: 5, grade: 3, description: null });
    });

    it('kod sukoba 409 javlja da je termin već ocijenjen', async () => {
        const user = userEvent.setup();
        mockApi({ [mine]: () => Response.json([meeting]), [create]: respond(409) });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);
        await user.click(screen.getByRole('button', { name: 'Ocjena 2' }));
        await user.click(screen.getByRole('button', { name: 'Pošalji recenziju' }));

        expect(await screen.findByText('Ovaj termin si već ocijenio.')).toBeVisible();
        expect(screen.getByText('Ocijenjeno ✓')).toBeVisible();
    });

    it('kod druge pogreške prikazuje poruku i ostavlja termin za ocjenjivanje', async () => {
        const user = userEvent.setup();
        mockApi({ [mine]: () => Response.json([meeting]), [create]: respond(500) });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);
        await user.click(screen.getByRole('button', { name: 'Ocjena 1' }));
        await user.click(screen.getByRole('button', { name: 'Pošalji recenziju' }));

        expect(await screen.findByText('Radnja nije uspjela. Pokušaj ponovno.')).toBeVisible();
        expect(screen.queryByText('Ocijenjeno ✓')).not.toBeInTheDocument();
    });

    it('Odustani zatvara formu bez slanja', async () => {
        const user = userEvent.setup();
        const send = vi.fn(respond(201));
        mockApi({ [mine]: () => Response.json([meeting]), [create]: send });
        render(<ReviewPage onBack={() => {}} />);

        await openForm(user);
        await user.click(screen.getByRole('button', { name: 'Odustani' }));

        expect(screen.queryByText('Ocijeni termin: Gitara')).not.toBeInTheDocument();
        expect(send).not.toHaveBeenCalled();
    });

    it('prikazuje pogrešku dohvata termina i Natrag vraća na profil', async () => {
        const user = userEvent.setup();
        const onBack = vi.fn();
        mockApi({ [mine]: respond(401) });
        render(<ReviewPage onBack={onBack} />);

        expect(await screen.findByText('Prijava je istekla. Prijavi se ponovno.')).toBeVisible();
        await user.click(screen.getByRole('button', { name: 'Natrag' }));
        expect(onBack).toHaveBeenCalledTimes(1);
    });
});
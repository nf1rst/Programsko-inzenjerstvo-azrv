import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import UserReviewsPage from '../pages/UserReviewsPage.jsx';
import { mockApi, respond } from './mockApi.js';

const about = 'GET /api/meetingReview/about/u1';
const reviews = [
    { id: 1, reviewerName: 'Ana', grade: 2, description: 'Kasnio je', createdAt: '2026-12-15T10:00:00Z' },
    { id: 2, reviewerName: 'Marko', grade: 5, description: 'Odlično', createdAt: '2026-12-01T10:00:00Z' },
    { id: 3, reviewerName: null, grade: 4, description: null, createdAt: '2026-12-10T10:00:00Z' }
];
const authors = () => screen.getAllByRole('listitem').map(li => li.querySelector('strong').textContent);

describe('Recenzije korisnika', () => {
    it('prikazuje prosjek, broj recenzija i podatke svake recenzije', async () => {
        mockApi({ [about]: () => Response.json(reviews) });
        render(<UserReviewsPage userId="u1" userName="ana@mail.com" onBack={() => {}} />);

        expect(await screen.findByText('3.7')).toBeVisible();
        expect(screen.getByText('★ prosjek · 3 recenzija')).toBeVisible();
        expect(screen.getByText('ana@mail.com')).toBeVisible();
        expect(screen.getByText('Odlično')).toBeVisible();
        expect(screen.getByText('★★★★★')).toBeVisible();
        expect(screen.getByText('Korisnik')).toBeVisible();
        expect(screen.getByText('Bez komentara.')).toBeVisible();
    });

    it('zadano slaže od najnovije, a izbornik mijenja strategiju sortiranja', async () => {
        const user = userEvent.setup();
        mockApi({ [about]: () => Response.json(reviews) });
        render(<UserReviewsPage userId="u1" userName="ana@mail.com" onBack={() => {}} />);

        await screen.findByText('Odlično');
        expect(authors()).toEqual(['Ana', 'Korisnik', 'Marko']);

        await user.selectOptions(screen.getByRole('combobox'), 'best');
        expect(authors()).toEqual(['Marko', 'Korisnik', 'Ana']);

        await user.selectOptions(screen.getByRole('combobox'), 'worst');
        expect(authors()).toEqual(['Ana', 'Korisnik', 'Marko']);
    });

    it('za korisnika bez recenzija prikazuje poruku i crticu umjesto prosjeka', async () => {
        mockApi({ [about]: () => Response.json([]) });
        render(<UserReviewsPage userId="u1" userName="ana@mail.com" onBack={() => {}} />);

        expect(await screen.findByText('Ovaj korisnik još nema recenzija.')).toBeVisible();
        expect(screen.getByText('–')).toBeVisible();
        expect(screen.queryByRole('listitem')).not.toBeInTheDocument();
    });

    it('prikazuje pogrešku dohvata', async () => {
        mockApi({ [about]: respond(404) });
        render(<UserReviewsPage userId="u1" userName="ana@mail.com" onBack={() => {}} />);

        expect(await screen.findByText('Traženi sadržaj ne postoji.')).toBeVisible();
        expect(screen.queryByText('Ovaj korisnik još nema recenzija.')).not.toBeInTheDocument();
    });

    it('gumb Natrag vraća na prethodnu stranicu', async () => {
        const user = userEvent.setup();
        const onBack = vi.fn();
        mockApi({ [about]: () => Response.json([]) });
        render(<UserReviewsPage userId="u1" userName="ana@mail.com" onBack={onBack} />);

        await user.click(screen.getByRole('button', { name: 'Natrag' }));

        expect(onBack).toHaveBeenCalledTimes(1);
    });
});
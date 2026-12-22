import { describe, expect, it, vi } from 'vitest';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AdminUsersPage from '../pages/AdminUsersPage.jsx';
import { mockApi, respond } from './mockApi.js';

const users = 'GET /api/admin/users';
const ana = {
    id: 'a', userName: 'ana.horvat@mail.com', bio: 'Učim gitaru',
    skills: [
        { skillName: 'Gitara', status: 2, level: 3 },
        { skillName: 'Šah', status: 1, level: 1 },
        { skillName: 'Kuhanje', status: 2, level: 2 }
    ]
};
const marko = { id: 'm', userName: 'marko@mail.com', bio: null, skills: [{ skillName: 'Engleski', status: 1, level: 2 }] };
const iva = { id: 'i', userName: 'iva@mail.com', bio: '', skills: [] };
const statValue = label => screen.getByText(label).closest('div').querySelector('strong').textContent;

function renderPage(props = {}) {
    return render(<AdminUsersPage adminEmail="admin@admin.com" onProfile={() => {}} onLogout={() => {}} {...props} />);
}

describe('Admin pregled korisnika', () => {
    it('prikazuje statistiku korisnika te ponuđenih i traženih vještina', async () => {
        mockApi({ [users]: () => Response.json([ana, marko, iva]) });
        renderPage();

        await screen.findByText('ana.horvat@mail.com');
        expect(statValue('Korisnika')).toBe('3');
        expect(statValue('Ponuđenih vještina')).toBe('2');
        expect(statValue('Traženih vještina')).toBe('2');
    });

    it('prikazuje inicijale, broj vještina, opis i vještine s razinom', async () => {
        mockApi({ [users]: () => Response.json([ana, marko, iva]) });
        renderPage();

        const anaRow = within((await screen.findByText('ana.horvat@mail.com')).closest('tr'));
        expect(anaRow.getByText('AH')).toBeVisible();
        expect(anaRow.getByText('3 vještine')).toBeVisible();
        expect(anaRow.getByText('Učim gitaru')).toBeVisible();
        expect(anaRow.getByText('Gitara · Pro')).toHaveClass('offer');
        expect(anaRow.getByText('Šah · Početnik')).toHaveClass('want');

        expect(screen.getByText('1 vještina')).toBeVisible();
        expect(screen.getByText('Nema vještina')).toBeVisible();
        expect(screen.getAllByText('Korisnik još nije dodao opis.')).toHaveLength(2);
    });

    it('pretražuje po korisničkom imenu i po nazivu vještine', async () => {
        const user = userEvent.setup();
        mockApi({ [users]: () => Response.json([ana, marko, iva]) });
        renderPage();
        await screen.findByText('ana.horvat@mail.com');

        await user.type(screen.getByRole('searchbox'), 'ENGLESKI');
        expect(screen.getByText('marko@mail.com')).toBeVisible();
        expect(screen.queryByText('ana.horvat@mail.com')).not.toBeInTheDocument();

        await user.clear(screen.getByRole('searchbox'));
        await user.type(screen.getByRole('searchbox'), 'iva');
        expect(screen.getByText('iva@mail.com')).toBeVisible();
        expect(screen.queryByText('marko@mail.com')).not.toBeInTheDocument();
    });

    it('prikazuje pogrešku kad korisnik nije administrator', async () => {
        mockApi({ [users]: respond(403) });
        renderPage();

        expect(await screen.findByText('Nemaš pravo pristupa ovom sadržaju.')).toBeVisible();
        expect(screen.queryByRole('table')).not.toBeInTheDocument();
    });

    it('gumbi u zaglavlju vode na profil i odjavljuju', async () => {
        const user = userEvent.setup();
        const onProfile = vi.fn();
        const onLogout = vi.fn();
        mockApi({ [users]: () => Response.json([]) });
        renderPage({ onProfile, onLogout });

        await user.click(screen.getByRole('button', { name: /admin@admin\.com/ }));
        await user.click(screen.getByRole('button', { name: 'Odjava' }));

        expect(onProfile).toHaveBeenCalledTimes(1);
        expect(onLogout).toHaveBeenCalledTimes(1);
    });
});
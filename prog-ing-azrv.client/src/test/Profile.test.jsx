import { describe, expect, it, vi } from 'vitest';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Profile from '../pages/Profile.jsx';
import { jsonSequence, mockApi, respond } from './mockApi.js';

const profile = { userName: 'Ana', bio: 'Volim šah.', skills: [], friends: [] };
const skill = { id: 8, name: 'Gitara' };
const catalog = 'GET /api/profile/catalog';
const getProfile = 'GET /api/profile';

function mockProfile(routes = {}) {
    mockApi({
        [getProfile]: () => Response.json(profile),
        'GET /api/admin/users': respond(403),
        ...routes
    });
}

function skillList(name) {
    return within(screen.getByRole('heading', { name }).closest('section'));
}

describe('Korisnički profil', () => {
    it('prikazuje korisnika i prijatelje te odvaja želje od ponude', async () => {
        mockProfile({
            [getProfile]: () => Response.json({
                ...profile,
                friends: [{ id: 'm1', name: 'Marko' }],
                skills: [{ id: 51, name: 'Šah', status: 1 }, { id: 63, name: 'Java', status: 2 }]
            })
        });
        render(<Profile />);

        expect(await screen.findByRole('heading', { name: 'Ana' })).toBeVisible();
        expect(screen.getByText('Marko')).toBeVisible();
        expect(skillList('Lista želja').getByText('Šah')).toBeVisible();
        expect(skillList('Lista želja').queryByText('Java')).not.toBeInTheDocument();
        expect(skillList('Lista ponude').getByText('Java')).toBeVisible();
        expect(skillList('Lista ponude').queryByText('Šah')).not.toBeInTheDocument();
        expect(screen.queryByRole('button', { name: 'Upravljanje vještinama' })).not.toBeInTheDocument();
    });

    it('administratoru omogućuje otvaranje upravljanja vještinama', async () => {
        const user = userEvent.setup();
        const open = vi.fn();
        mockProfile({ 'GET /api/admin/users': () => Response.json([]) });
        render(<Profile onOpenAdminSkills={open} />);

        await user.click(await screen.findByRole('button', { name: 'Upravljanje vještinama' }));
        expect(open).toHaveBeenCalledTimes(1);
    });

    it('sprema promijenjeni opis i prikazuje podatke s poslužitelja', async () => {
        const user = userEvent.setup();
        const save = vi.fn(respond(204));
        mockProfile({
            [getProfile]: jsonSequence(profile, { ...profile, bio: 'Učim Javu.' }),
            'PUT /api/profile/bio': save
        });
        render(<Profile />);

        await user.click(await screen.findByRole('button', { name: 'Uredi opis' }));
        const bio = screen.getByLabelText('Opis profila');
        await user.clear(bio);
        await user.type(bio, 'Učim Javu.');
        await user.click(screen.getByRole('button', { name: 'Spremi' }));

        expect(save).toHaveBeenCalledExactlyOnceWith({ bio: 'Učim Javu.' });
        expect(await screen.findByText('Učim Javu.')).toBeVisible();
        expect(screen.queryByLabelText('Opis profila')).not.toBeInTheDocument();
    });

    it.each([['Lista želja', 1], ['Lista ponude', 2]])('dodaje vještinu na popis „%s” s odabranom razinom',
        async (list, status) => {
            const user = userEvent.setup();
            const add = vi.fn(respond(204));
            const updated = { ...profile, skills: [{ id: 73, name: skill.name, status, level: 3 }] };
            mockProfile({
                [getProfile]: jsonSequence(profile, updated),
                [catalog]: () => Response.json([skill]),
                'POST /api/profile/skills': add
            });
            render(<Profile />);

            await user.click(await screen.findByRole('button', { name: `Dodaj vještinu: ${list}` }));
            await user.selectOptions(await screen.findByRole('combobox', { name: 'Vještina' }), 'Gitara');
            await user.selectOptions(screen.getByRole('combobox', { name: 'Razina' }), 'Napredna');
            await user.click(screen.getByRole('button', { name: 'Dodaj' }));

            expect(add).toHaveBeenCalledExactlyOnceWith({ skillId: 8, status, level: 3 });
            expect(await skillList(list).findByText('Gitara')).toBeVisible();
        });

    it('upozorava na duplikat i ostavlja obrazac otvorenim', async () => {
        const user = userEvent.setup();
        mockProfile({
            [getProfile]: () => Response.json({ ...profile, skills: [{ id: 73, name: 'Gitara', status: 1 }] }),
            [catalog]: () => Response.json([skill]),
            'POST /api/profile/skills': respond(409)
        });
        render(<Profile />);

        await user.click(await screen.findByRole('button', { name: 'Dodaj vještinu: Lista želja' }));
        await user.selectOptions(await screen.findByRole('combobox', { name: 'Vještina' }), 'Gitara');
        await user.click(screen.getByRole('button', { name: 'Dodaj' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Ova vještina već je na popisu.');
        expect(screen.getByRole('combobox', { name: 'Vještina' })).toHaveDisplayValue('Gitara');
        expect(skillList('Lista želja').getAllByRole('listitem')).toHaveLength(1);
    });

    it('uklanja odabranu vještinu s profila i osvježava popis', async () => {
        const user = userEvent.setup();
        const remove = vi.fn(respond(204));
        const before = { ...profile, skills: [{ id: 73, name: 'Gitara', status: 2 }] };
        mockProfile({
            [getProfile]: jsonSequence(before, profile),
            'DELETE /api/profile/skills/73': remove
        });
        render(<Profile />);

        await user.click(await screen.findByRole('button', { name: 'Ukloni Gitara' }));

        expect(remove).toHaveBeenCalledTimes(1);
        expect(await skillList('Lista ponude').findByText('Nema dodanih vještina.')).toBeVisible();
    });

    it('nakon isteka prijave omogućuje povratak na prijavu', async () => {
        const user = userEvent.setup();
        const signedOut = vi.fn();
        mockProfile({ [getProfile]: respond(401) });
        render(<Profile onSignedOut={signedOut} />);

        expect(await screen.findByRole('alert')).toHaveTextContent('Prijava je istekla.');
        await user.click(screen.getByRole('button', { name: 'Povratak na prijavu' }));
        expect(signedOut).toHaveBeenCalledTimes(1);
    });

    it('odjavljuje korisnika nakon uspješnog odgovora', async () => {
        const user = userEvent.setup();
        const signedOut = vi.fn();
        const logout = vi.fn(respond(204));
        mockProfile({ 'POST /api/auth/logout': logout });
        render(<Profile onSignedOut={signedOut} />);

        await user.click(await screen.findByRole('button', { name: 'Odjava' }));

        expect(logout).toHaveBeenCalledTimes(1);
        expect(signedOut).toHaveBeenCalledTimes(1);
    });
});

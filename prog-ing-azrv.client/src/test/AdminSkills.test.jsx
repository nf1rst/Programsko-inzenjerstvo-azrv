import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AdminSkills from '../pages/AdminSkills.jsx';
import { jsonSequence, mockApi, respond } from './mockApi.js';

const category = { id: 5, name: 'Glazba' };
const skill = { id: 23, name: 'Gitara', categoryName: 'Glazba' };
const categories = 'GET /api/SkillCategory/all';
const skills = 'GET /api/Skill/all';

function renderAdmin(routes = {}) {
    mockApi({
        [categories]: () => Response.json([category]),
        [skills]: () => Response.json([]),
        ...routes
    });
    const user = userEvent.setup();
    render(<AdminSkills />);
    return user;
}

describe('Administratorsko upravljanje vještinama i kategorijama', () => {
    it('bez kategorija onemogućuje dodavanje vještine', async () => {
        renderAdmin({ [categories]: () => Response.json([]) });

        expect(await screen.findByText('Najprije dodaj kategoriju.')).toBeVisible();
        expect(screen.getByRole('button', { name: 'Dodaj vještinu' })).toBeDisabled();
    });

    it.each([
        ['   ', 'Upiši naziv kategorije.'],
        ['  glAZba ', 'Kategorija s tim nazivom već postoji.']
    ])('odbija neispravan naziv kategorije „%s” prije slanja', async (name, message) => {
        const create = vi.fn(respond(201));
        const user = renderAdmin({ 'POST /api/SkillCategory/create': create });
        await screen.findByRole('option', { name: 'Glazba' });

        await user.type(screen.getByLabelText('Naziv kategorije'), name);
        await user.click(screen.getByRole('button', { name: 'Dodaj kategoriju' }));

        expect(screen.getByRole('alert')).toHaveTextContent(message);
        expect(create).not.toHaveBeenCalled();
    });

    it('dodaje kategoriju bez rubnih razmaka i nudi je na popisu', async () => {
        const create = vi.fn(respond(201));
        const user = renderAdmin({
            [categories]: jsonSequence([], [category]),
            'POST /api/SkillCategory/create': create
        });
        await screen.findByText('Nema kategorija.');

        await user.type(screen.getByLabelText('Naziv kategorije'), '  Glazba  ');
        await user.click(screen.getByRole('button', { name: 'Dodaj kategoriju' }));

        expect(create).toHaveBeenCalledExactlyOnceWith({ name: 'Glazba' });
        expect(await screen.findByRole('option', { name: 'Glazba' })).toHaveValue('5');
        expect(screen.getByRole('status')).toHaveTextContent('Kategorija je dodana.');
        expect(screen.getByRole('button', { name: 'Dodaj vještinu' })).toBeEnabled();
    });

    it('za dodavanje vještine traži odabir kategorije', async () => {
        const user = renderAdmin();
        await screen.findByRole('option', { name: 'Glazba' });

        await user.type(screen.getByLabelText('Naziv vještine'), 'Gitara');
        await user.click(screen.getByRole('button', { name: 'Dodaj vještinu' }));

        expect(screen.getByRole('alert')).toHaveTextContent('Upiši naziv vještine i odaberi kategoriju.');
    });

    it('šalje vještinu s brojčanim ID-jem kategorije i osvježava popis', async () => {
        const create = vi.fn(respond(201));
        const user = renderAdmin({
            [skills]: jsonSequence([], [skill]),
            'POST /api/Skill/create': create
        });
        await screen.findByRole('option', { name: 'Glazba' });

        await user.type(screen.getByLabelText('Naziv vještine'), 'Gitara');
        await user.selectOptions(screen.getByLabelText('Kategorija'), 'Glazba');
        await user.click(screen.getByRole('button', { name: 'Dodaj vještinu' }));

        expect(create).toHaveBeenCalledExactlyOnceWith({ name: 'Gitara', skillCategoryId: 5 });
        expect(await screen.findByRole('button', { name: 'Izbriši vještinu Gitara' })).toBeVisible();
        expect(screen.getByLabelText('Naziv vještine')).toHaveValue('');
    });

    it('nakon odustajanja od brisanja zadržava vještinu bez poziva DELETE', async () => {
        const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
        const remove = vi.fn(respond(204));
        const user = renderAdmin({
            [skills]: () => Response.json([skill]),
            'DELETE /api/Skill/delete?id=23': remove
        });
        const button = await screen.findByRole('button', { name: 'Izbriši vještinu Gitara' });

        await user.click(button);

        expect(confirm).toHaveBeenCalledWith(expect.stringContaining('Gitara'));
        expect(remove).not.toHaveBeenCalled();
        expect(button).toBeVisible();
    });

    it.each([
        ['vještinu Gitara', skills, [skill], '/api/Skill/delete?id=23', 'Nema vještina.'],
        ['kategoriju Glazba', categories, [category], '/api/SkillCategory/delete?id=5', 'Nema kategorija.']
    ])('nakon potvrde briše stavku „%s” i osvježava popis', async (name, route, items, path, empty) => {
        const confirm = vi.spyOn(window, 'confirm').mockReturnValue(true);
        const remove = vi.fn(respond(204));
        const user = renderAdmin({
            [route]: jsonSequence(items, []),
            [`DELETE ${path}`]: remove
        });

        await user.click(await screen.findByRole('button', { name: `Izbriši ${name}` }));

        expect(confirm).toHaveBeenCalledTimes(1);
        expect(remove).toHaveBeenCalledTimes(1);
        expect(await screen.findByText(empty)).toBeVisible();
    });

    it('kod zabrane pristupa ne prikazuje dodavanje kao uspješno', async () => {
        const user = renderAdmin({ 'POST /api/SkillCategory/create': respond(403) });
        await screen.findByRole('option', { name: 'Glazba' });

        await user.type(screen.getByLabelText('Naziv kategorije'), 'Sport');
        await user.click(screen.getByRole('button', { name: 'Dodaj kategoriju' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Samo administrator može izvršiti ovu radnju.');
        expect(screen.queryByRole('status')).not.toBeInTheDocument();
    });
});

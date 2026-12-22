import { describe, expect, it } from 'vitest';
import { toReviewView } from '../utils/reviewAdapter.js';
import { REVIEW_SORTS } from '../utils/reviewSorts.js';

const dto = { id: 7, reviewerName: 'Ana', grade: 4, description: 'Super termin', createdAt: '2026-12-15T10:00:00Z' };

describe('Adapter: toReviewView', () => {
    it('pretvara recenziju s backenda u oblik za prikaz', () => {
        const view = toReviewView(dto);

        expect(view).toMatchObject({ id: 7, author: 'Ana', grade: 4, stars: '★★★★☆', text: 'Super termin' });
        expect(view.date).toMatch(/15\.\s?12\.\s?2026/);
        expect(view.time).toBe(Date.parse('2026-12-15T10:00:00Z'));
    });

    it.each([
        [1, '★☆☆☆☆'],
        [3, '★★★☆☆'],
        [5, '★★★★★']
    ])('ocjenu %i prikazuje kao %s', (grade, stars) => {
        expect(toReviewView({ ...dto, grade }).stars).toBe(stars);
    });

    it('koristi zamjenski tekst kad nema autora ni opisa', () => {
        const view = toReviewView({ ...dto, reviewerName: null, description: null });

        expect(view.author).toBe('Korisnik');
        expect(view.text).toBe('Bez komentara.');
    });
});

describe('Strategy: REVIEW_SORTS', () => {
    const old = { grade: 5, time: 1 };
    const middle = { grade: 2, time: 2 };
    const recent = { grade: 4, time: 3 };
    const sortBy = key => [old, middle, recent].sort(REVIEW_SORTS[key].compare);

    it('nudi tri strategije s nazivima za izbornik', () => {
        expect(Object.keys(REVIEW_SORTS)).toEqual(['newest', 'best', 'worst']);
        expect(Object.values(REVIEW_SORTS).map(s => s.label))
            .toEqual(['Najnovije', 'Najbolja ocjena', 'Najlošija ocjena']);
    });

    it.each([
        ['newest', [recent, middle, old]],
        ['best', [old, recent, middle]],
        ['worst', [middle, recent, old]]
    ])('strategija %s slaže recenzije ispravnim redom', (key, expected) => {
        expect(sortBy(key)).toEqual(expected);
    });
});
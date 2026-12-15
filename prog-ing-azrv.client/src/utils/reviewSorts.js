export const REVIEW_SORTS = {
    newest: { label: 'Najnovije', compare: (a, b) => b.time - a.time },
    best: { label: 'Najbolja ocjena', compare: (a, b) => b.grade - a.grade },
    worst: { label: 'Najlošija ocjena', compare: (a, b) => a.grade - b.grade }
};

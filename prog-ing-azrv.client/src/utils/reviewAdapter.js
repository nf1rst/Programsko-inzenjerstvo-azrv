export const toReviewView = r => ({
    id: r.id,
    author: r.reviewerName || 'Korisnik',
    grade: r.grade,
    stars: '★'.repeat(r.grade) + '☆'.repeat(5 - r.grade),
    text: r.description || 'Bez komentara.',
    date: new Date(r.createdAt).toLocaleDateString('hr-HR'),
    time: new Date(r.createdAt).getTime()
});

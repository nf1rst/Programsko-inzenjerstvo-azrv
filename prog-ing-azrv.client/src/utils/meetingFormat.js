// Backend vraća status kao string (MeetingRequestStaus), UI treba hrvatsku oznaku.
const STATUS_LABELS = {
    Pending: 'Na čekanju',
    Accepted: 'Prihvaćen',
    Declined: 'Odbijen'
};

const STATUS_VARIANTS = {
    Pending: 'pending',
    Accepted: 'accepted',
    Declined: 'declined'
};

export const isPending = status => status === 'Pending';

export const formatStatus = status => STATUS_LABELS[status] ?? status;

export const statusVariant = status => STATUS_VARIANTS[status] ?? 'pending';

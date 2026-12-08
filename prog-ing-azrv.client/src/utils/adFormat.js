const MODE_LABELS = { OnSite: 'Uživo', Remote: 'Online' };

export const formatMode = mode => MODE_LABELS[mode] ?? mode;

export const formatDate = iso => (iso ? new Date(iso).toLocaleDateString('hr-HR') : '');

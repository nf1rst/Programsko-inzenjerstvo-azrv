import { useState } from 'react';
import Login from './pages/Login.jsx';
import Register from './pages/Register.jsx';
import Profile from './pages/Profile.jsx';
import AdminSkills from './pages/AdminSkills.jsx';
import AdsPage from './pages/AdsPage.jsx';
import AdDetailsPage from './pages/AdDetailsPage.jsx';
import { authService } from './services/authService.js';

function App() {
    const [page, setPage] = useState('login');
    const [adId, setAdId] = useState(null);
    const [successMessage, setSuccessMessage] = useState('');

    if (page === 'admin-skills') {
        return <AdminSkills onBack={() => setPage('profile')} />;
    }
    if (page === 'profile') {
        return <Profile onAdminSkills={() => setPage('admin-skills')} onSignedOut={() => { setSuccessMessage(''); setPage('login'); }} />;
    async function logout() {
        try { await authService.logout(); } catch { /* sesija je ionako istekla */ }
        setSuccessMessage('');
        setPage('login');
    }

    if (page === 'adDetails') {
        return <AdDetailsPage key={adId} adId={adId} onBack={() => setPage('ads')} onLogout={logout} />;
    }
    if (page === 'ads') {
        return <AdsPage
            onBack={() => setPage('profile')}
            onLogout={logout}
            onOpenAd={id => { setAdId(id); setPage('adDetails'); }} />;
    }
    if (page === 'profile') {
        return <Profile onOpenAds={() => setPage('ads')} onSignedOut={() => { setSuccessMessage(''); setPage('login'); }} />;
    }
    if (page === 'register') {
        return <Register onGoToLogin={() => setPage('login')} onRegistered={() => {
            setSuccessMessage('Registracija uspješna! Sada se možeš prijaviti.');
            setPage('login');
        }} />;
    }
    return <Login message={successMessage} onLoggedIn={() => setPage('profile')}
        onGoToRegister={() => { setSuccessMessage(''); setPage('register'); }} />;
}

export default App;

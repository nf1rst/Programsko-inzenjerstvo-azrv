import { useState } from 'react';
import Login from './pages/Login.jsx';
import Register from './pages/Register.jsx';
import Profile from './pages/Profile.jsx';
import AdsPage from './pages/AdsPage.jsx';
import AdDetailsPage from './pages/AdDetailsPage.jsx';
import AdminUsersPage from './pages/AdminUsersPage.jsx';
import { authService } from './services/authService.js';
import { adminService } from './services/adminService.js';

function App() {
    const [page, setPage] = useState('login');
    const [adId, setAdId] = useState(null);
    const [successMessage, setSuccessMessage] = useState('');
    const [userEmail, setUserEmail] = useState('');

    async function logout() {
        try { await authService.logout(); } catch { /* sesija je ionako istekla */ }
        setSuccessMessage('');
        setPage('login');
    }

    async function handleLoggedIn(email) {
        setUserEmail(email);
        try {
            await adminService.getUsers();
            setPage('adminUsers');
        } catch {
            setPage('profile');
        }
    }

    if (page === 'adminUsers') {
        return <AdminUsersPage adminEmail={userEmail} onProfile={() => setPage('profile')} onLogout={logout} />;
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
    return <Login message={successMessage} onLoggedIn={handleLoggedIn}
        onGoToRegister={() => { setSuccessMessage(''); setPage('register'); }} />;
}

export default App;

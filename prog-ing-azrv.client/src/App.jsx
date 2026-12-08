import { useState } from 'react';
import Login from './pages/Login.jsx';
import Register from './pages/Register.jsx';
import Profile from './pages/Profile.jsx';
import AdminSkills from './pages/AdminSkills.jsx';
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
    const [isAdmin, setIsAdmin] = useState(false);

    async function logout() {
        try { await authService.logout(); } catch { /* sesija je ionako istekla */ }
        setIsAdmin(false);
        setSuccessMessage('');
        setPage('login');
    }

    async function handleLoggedIn(email) {
        setUserEmail(email);
        setIsAdmin(false);
        try {
            await adminService.getUsers();
            setIsAdmin(true);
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
    if (page === 'admin-skills' && isAdmin) {
        return <AdminSkills onBack={() => setPage('profile')} />;
    }
    if (page === 'profile') {
        return <Profile onAdminSkills={isAdmin ? () => setPage('admin-skills') : undefined} onOpenAds={() => setPage('ads')} onSignedOut={() => { setIsAdmin(false); setSuccessMessage(''); setPage('login'); }} />;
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

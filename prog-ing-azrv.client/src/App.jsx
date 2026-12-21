import { useState } from 'react';
import Login from './pages/Login.jsx';
import Register from './pages/Register.jsx';
import Profile from './pages/Profile.jsx';
import AdsPage from './pages/AdsPage.jsx';
import AdDetailsPage from './pages/AdDetailsPage.jsx';
import AdminUsersPage from './pages/AdminUsersPage.jsx';
import AdminSkills from './pages/AdminSkills.jsx';
import MeetingRequestsPage from './pages/MeetingRequestsPage.jsx';
import ReviewPage from './pages/ReviewPage.jsx';
import UserReviewsPage from './pages/UserReviewsPage.jsx';
import CreateAdPage from './pages/CreateAdPage.jsx';
import { authService } from './services/authService.js';
import { adminService } from './services/adminService.js';

function App() {
    const [page, setPage] = useState('login');
    const [adId, setAdId] = useState(null);
    const [reviewUser, setReviewUser] = useState(null);
    const [successMessage, setSuccessMessage] = useState('');
    const [userEmail, setUserEmail] = useState('');
    const [isAdmin, setIsAdmin] = useState(false);

    async function logout() {
        try { await authService.logout(); } catch { /* sesija je ionako istekla */ }
        setSuccessMessage('');
        setIsAdmin(false);
        setPage('login');
    }

    async function handleLoggedIn(email) {
        setUserEmail(email);
        try {
            await adminService.getUsers();   // only admins get 200 here
            setIsAdmin(true);
        } catch {
            setIsAdmin(false);
        }
        setPage('profile');
    }

    if (page === 'adminUsers') {
        return <AdminUsersPage adminEmail={userEmail} onProfile={() => setPage('profile')} onLogout={logout} />;
    }
    if (page === 'adminSkills') {
        return <AdminSkills onBack={() => setPage('profile')} />;
    }
    if (page === 'requests') {
        return <MeetingRequestsPage onBack={() => setPage('profile')} onLogout={logout} />;
    }
    if (page === 'createAd') {
        return <CreateAdPage onBack={() => setPage('profile')} onLogout={logout} onCreated={() => setPage('ads')} />;
    }
    if (page === 'reviews') {
        return <ReviewPage onBack={() => setPage('profile')} />;
    }
    if (page === 'userReviews') {
        return <UserReviewsPage userId={reviewUser.id} userName={reviewUser.name} onBack={() => setPage('adDetails')} />;
    }
    if (page === 'adDetails') {
        return <AdDetailsPage key={adId} adId={adId} onBack={() => setPage('ads')} onLogout={logout}
            onOpenReviews={(id, name) => { setReviewUser({ id, name }); setPage('userReviews'); }} />;
    }
    if (page === 'ads') {
        return <AdsPage
            onBack={() => setPage('profile')}
            onLogout={logout}
            onOpenAd={id => { setAdId(id); setPage('adDetails'); }} />;
    }
    if (page === 'profile') {
        return <Profile
            isAdmin={isAdmin}
            onOpenAds={() => setPage('ads')}
            onOpenReviews={() => setPage('reviews')}
            onOpenRequests={() => setPage('requests')}
            onOpenCreateAd={() => setPage('createAd')}
            onOpenAdminSkills={() => setPage('adminSkills')}
            onOpenAdminUsers={() => setPage('adminUsers')}
            onSignedOut={() => { setSuccessMessage(''); setIsAdmin(false); setPage('login'); }} />;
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
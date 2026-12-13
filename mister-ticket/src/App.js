import Navigation from "./components/Navigation";
import LoginPage from './pages/Login';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import RegisterPage from './pages/Register';
import HomePage from './pages/Home';
import UserPage from './pages/User';
import EventPage from './pages/Event';
import PaymentPage from './pages/Payment';
import ManagementPage from './pages/Management';
import ManageEventPage from './pages/ManageEvents';
import ManagePlacesPage from './pages/ManagePlaces';
import DashboardPage from './pages/Dashboard';
import ManageZonesPage from "./pages/ManageZones";

const App = () => {

    return (
        <BrowserRouter>
            <Navigation/>
            <Routes>
                <Route path="/" element={<Navigate to="/home" replace />} />
                <Route path="/home" element={<HomePage/>} />
                <Route path="/login" element={<LoginPage />} />
                <Route path="/register" element={<RegisterPage/>} />
                <Route path="/user" element={<UserPage />}/>
                <Route path="/event/:id" element={<EventPage />}/>
                <Route path="/payment/:reservationId" element={<PaymentPage />}/>
                <Route path="/management" element={<ManagementPage />}/>
                <Route path="/management/events" element={<ManageEventPage />}/>
                <Route path="/management/places" element={<ManagePlacesPage />}/>
                <Route path="/management/dashboard" element={<DashboardPage />}/>
                <Route path="/management/place/:placeId/zones" element={<ManageZonesPage />}/>
            </Routes>
        </BrowserRouter>
    );
};

export default App;

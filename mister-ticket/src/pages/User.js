import '../styles/styles.css';
import { logout, getHistoryReservation, getQRCode, getPDFTicket, changePassword } from '../services/booking-api';
import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { jwtDecode } from "jwt-decode";

const UserPage = () => {

    const navigate = useNavigate();
    const [reservations, setReservations] = useState([]);
    const [qrCode, setQrCode] = useState(null);
    const [qrReservationId, setQrReservationId] = useState(null);
    const [currentPassword, setCurrentPassword] = useState("");
    const [newPassword, setNewPassword] = useState("");

    const handleLogout = () => {
        logout();
        navigate("/login");
    }

    //user data jwt.io
    const token = localStorage.getItem("accessToken");


    useEffect(() => {

        if (token === null) {
            navigate("/login");
            return;
        }

        const loadReservations = async () => {
            try {
                const data = await getHistoryReservation();
                setReservations(data);
            }
            catch (error) {
                console.error("Could not load reservations");
            }
        };

        loadReservations();

    }, [token, navigate]);

    if (token == null) {
        return navigate("/login");
    }
    const decodeToken = jwtDecode(token);

    const userId = decodeToken[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ];
    const name = decodeToken[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
    ];
    const email = decodeToken[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
    ];

    const showQRCode = async (reservationId) => {
        try {
            const data = await getQRCode(reservationId);
            setQrCode(data);
            setQrReservationId(reservationId);
        }
        catch (error) {
            alert("Could not load QR Code");
        }
    };

    const showPdf = async (reservationId) => {
        try {
            const pdf = await getPDFTicket(reservationId);
            const url = window.URL.createObjectURL(pdf);
            window.open(url);
        }
        catch (error) {
            alert("Could not load PDF ticket");
        }
    };

    const handleChangePassword = async () => {
        try {
            await changePassword(currentPassword, newPassword);
            alert("Password changed");
            setCurrentPassword("");
            setNewPassword("");
        }
        catch (error) {
            alert("Current password is incorrect");
        }
    };

    return (
        <div className="user-page">
            <h1>My Account</h1>
            <h2>User Information</h2>
            <p>User ID: {userId}</p>
            <p>Name: {name}</p>
            <p>Email: {email}</p>

            <h2>Change Password</h2>
            <input type="password" placeholder="Current Password" value={currentPassword} onChange={(e) => setCurrentPassword(e.target.value)} />
            <input type="password" placeholder="New Password" value={newPassword} onChange={(e) => setNewPassword(e.target.value)} />
            <button onClick={handleChangePassword}> Change Password</button>
            <button onClick={handleLogout}>Logout</button>

            <h2>My Reservations</h2>
            {[...reservations].reverse().map(reservation => (
                <div className="reservation-card" key={reservation.id}>
                    <p>Reservation id: {reservation.id}</p>
                    <p>Event: {reservation.event}</p>
                    <p>Event Date: {reservation.eventDate}</p>
                    <p>Status: {reservation.status}</p>
                    <span>Seats:</span>
                    {reservation.seats.map(seat => (
                        <span key={seat.row + "-" + seat.number}> row:{seat.row}, seat number: {seat.number}{" "}</span>
                    ))}
                    <p>Amount: {reservation.paymentAmount} € </p>
                    {reservation.status === "Pending" && (
                        <div>
                            <button onClick={() => navigate("/payment/" + reservation.id)}>Pay or Cancel Reservation</button>
                        </div>
                    )}

                    {reservation.status === "Paid" && (
                        <div>
                            <button onClick={() => showQRCode(reservation.id)}>QR Code</button>
                            <button onClick={() => showPdf(reservation.id)} >PDF Ticket</button>
                            {qrReservationId === reservation.id && qrCode != null && (
                                <div>
                                    <img src={qrCode} alt="Ticket QR Code" width="200" />
                                </div>
                            )}
                        </div>
                    )}

                </div>
            ))
            }
        </div >
    );
};

export default UserPage;
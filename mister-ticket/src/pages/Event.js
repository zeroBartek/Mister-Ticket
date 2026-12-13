import { getEvent, getEventSeats, bookSeats } from '../services/booking-api';
import '../styles/styles.css';
import { useParams, useNavigate } from "react-router-dom";
import React, { useState, useEffect } from 'react';
import * as signalR from "@microsoft/signalr";
import { jwtDecode } from "jwt-decode";


const EventPage = () => {
    const [event, setEvent] = useState(null);
    const [seats, setSeats] = useState([]);
    const [selectedSeats, setSelectedSeats] = useState([]);
    const { id } = useParams();
    const navigate = useNavigate();
    const refresh_interval = 3000;

    useEffect(() => {

        const loadSeats = async () => {
            try {
                const seatsData = await getEventSeats(id);
                setSeats(seatsData);
            }
            catch (error) {
                console.error("Could not load seats");
            }
        };

        const loadEvent = async () => {
            try {
                const data = await getEvent(id);
                setEvent(data);
                await loadSeats();
            }
            catch (error) {
                console.error("Could not load event");
            }
        };

        loadEvent();

        const connection = new signalR.HubConnectionBuilder().withUrl("http://localhost:5213/seatHub").withAutomaticReconnect().build();
        connection.on("SeatsUpdated", () => {
            loadSeats();
        });

        //place libre
        connection.on("GlobalNotification", (message) => {
            alert(message);
        });

        //pour reserve place
        connection.on("ConfirmationMessage", (notificationUserId, message) => {

            const token = localStorage.getItem("accessToken");

            if (token == null) {
                return;
            }

            const decodeToken = jwtDecode(token);

            const userId = decodeToken[
                "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
            ];

            if (Number(userId) === Number(notificationUserId)) {
                alert(message);
            }
        });

        connection.start().catch(error => console.error("SignalR connection error", error));
        const interval = setInterval(() => {
            loadSeats();
        }, refresh_interval);


        return () => {
            clearInterval(interval);
            connection.stop();
        };

    }, [id]);

    const selectSeat = (seat) => {

        if (seat.status !== "Available") {
            return;
        }

        if (selectedSeats.includes(seat.eventSeatId)) {
            const newSelectedSeats = selectedSeats.filter(id => id !== seat.eventSeatId);
            setSelectedSeats(newSelectedSeats);
        }
        else {
            setSelectedSeats([...selectedSeats, seat.eventSeatId]);
        }
    };

    if (event === null) {
        return <p>Show event problem</p>;
    }

    let totalPrice = 0;

    seats.forEach(seat => {
        if (selectedSeats.includes(seat.eventSeatId)) {
            totalPrice = totalPrice + seat.price;
        }
    });

    const bookingSeats = async () => {
        if (selectedSeats.length === 0) {
            return;
        }
        try {
            const result = await bookSeats(id, selectedSeats);
            setSelectedSeats([]);
            navigate("/payment/" + result.reservationId);
        } catch (error) {
            console.error("Error booking seats", error.response?.data);
        }
    };

    const zones = [...new Set(seats.map(seat => seat.zone))];

    return (
        <div className="EventDetails">

            <h1>{event.name}</h1>
            <p>Date: {event.date}</p>
            <p>Description: {event.description}</p>
            <p>Place: {event.place?.name}</p>

            <h2>Seats</h2>

            <div className="seats-container">
                {zones.map(zone => {
                    const zoneSeats = seats.filter(seat => seat.zone === zone);
                    const zoneColor = zoneSeats[0].zoneColor;
                    const zonePrice = zoneSeats[0].price;

                    const zoneRows = [...new Set(zoneSeats.map(seat => seat.row))];

                    return (
                        <div key={zone} className="zone-block" style={{ backgroundColor: zoneColor + "22" }}>
                            <h2 className="zone-title">{zone} - {zonePrice} €</h2>

                            {zoneRows.map(row => (
                                <div key={row} className="seat-row">
                                    <span className="row-label">Row {row}</span>

                                    <div className="row-seats">
                                        {zoneSeats.filter(seat => seat.row === row).map(seat => {
                                                let seatClass = "seat-available";

                                                if (seat.status === "Reserved") {
                                                    seatClass = "seat-reserved";
                                                }

                                                if (seat.status === "Paid") {
                                                    seatClass = "seat-paid";
                                                }

                                                if (selectedSeats.includes(seat.eventSeatId)) {
                                                    seatClass = "seat-selected";
                                                }

                                                return (
                                                    <button key={seat.eventSeatId} onClick={() => selectSeat(seat)} disabled={seat.status !== "Available"} className={seatClass}>{seat.number}</button>
                                                );
                                            })}
                                    </div>
                                </div>
                            ))}
                        </div>
                    );
                })}
            </div>
            <div className="seat-legend">

                <div>
                    <span className="legend-seat seat-available"></span>
                    Available
                </div>

                <div>
                    <span className="legend-seat seat-reserved"></span>
                    Reserved
                </div>

                <div>
                    <span className="legend-seat seat-paid"></span>
                    Paid
                </div>
            </div>
            <h3>Total: {totalPrice} €</h3>
            <button disabled={selectedSeats.length === 0} onClick={bookingSeats}>Book</button>
        </div>
    );
}

export default EventPage;
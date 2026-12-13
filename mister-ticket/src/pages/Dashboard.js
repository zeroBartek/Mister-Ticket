import React, { useEffect, useState } from "react";
import '../styles/styles.css';
import { getDashboard, getAllEventsForDashboard } from "../services/booking-api";
import * as signalR from "@microsoft/signalr";

const DashboardPage = () => {

    const [dashboard, setDashboard] = useState(null);
    const [events, setEvents] = useState([]);
    const [eventId, setEventId] = useState("");

    useEffect(() => {

        const loadEvents = async () => {
            try {
                const data = await getAllEventsForDashboard();
                setEvents(data);
            }
            catch (error) {
                console.error("Could not load events");
            }
        };

        loadEvents();

    }, []);


    useEffect(() => {

        if (eventId === null) {
            setDashboard(null);
            return;
        }

        setDashboard(null);

        const loadDashboard = async () => {
            try {
                const data = await getDashboard(eventId);
                setDashboard(data);
            }
            catch (error) {
                console.error("Could not load dashboard");
            }
        };

        loadDashboard();

        const connection = new signalR.HubConnectionBuilder().withUrl("http://localhost:5213/seatHub").withAutomaticReconnect().build();

        connection.on("DashboardUpdated", () => {
            loadDashboard();
        });

        connection.start()
            .catch(error => {
                console.error("SignalR error", error);
            });

        return () => {
            connection.stop();
        };

    }, [eventId]);


    return (
        <div className="dashboard">

            <h1>Organizer Dashboard</h1>

            <select value={eventId} onChange={(e) => setEventId(e.target.value)}>
                <option value="">Choose an event</option>

                {events.map(event => (
                    <option key={event.id} value={event.id}>
                        {event.name}
                    </option>
                ))}
            </select>

            {eventId && dashboard === null && (
                <p>Loading dashboard...</p>
            )}

            {dashboard && (
                <div>
                    <h2>{dashboard.eventName}</h2>
                    <p>Total seats: {dashboard.totalSeats}</p>
                    <p>Available seats: {dashboard.availableSeats}</p>
                    <p>Reserved seats: {dashboard.reservedSeats}</p>
                    <p>Paid seats: {dashboard.paidSeats}</p>
                    <p>Reservations: {dashboard.reservations}</p>
                    <p>Fill rate: {dashboard.fillRate} %</p>
                    <p>Revenue: {dashboard.revenue} €</p>
                </div>
            )}

        </div>
    );
};

export default DashboardPage;
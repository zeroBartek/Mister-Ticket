import React, { useEffect, useState } from "react";
import { getAllEvents, getAllPlaces, addEvent, deleteEvent, updateEvent, setInactiveEvent } from "../services/booking-api";
import SearchForm from '../components/search-form';

const ManageEventsPage = () => {
    const [events, setEvents] = useState([]);
    const [places, setPlaces] = useState([]);
    const [eventUpdateId, setEventUpdateId] = useState(null);

    const [name, setName] = useState("");
    const [date, setDate] = useState("");
    const [description, setDescription] = useState("");
    const [placeId, setPlaceId] = useState("");

    const loadEvents = async () => {
    const data = await getAllEvents();
    setEvents(data);
    };

    const loadPlaces = async () => {
    const data = await getAllPlaces();
    setPlaces(data);
    };

    useEffect(() => {

        const loadData = async () => {
await loadEvents();
await loadPlaces();

        };
        loadData();
    }, []);

    const handleFormSubmit = async (e) => {
        e.preventDefault();

        let id = 0;

        if (eventUpdateId !== null) {
            id = eventUpdateId;
        }
        const event = {
            id: id,
            name: name,
            date: date,
            description: description,
            placeId: Number(placeId)
        };

        if (eventUpdateId === null) {
            await addEvent(event);
        } else {
            await updateEvent(event);
        }

        await loadEvents();

        setEventUpdateId(null);
        setName("");
        setDate("");
        setDescription("");
        setPlaceId("");
    }

    const handleDeleteEvent = async (id) => {
        await deleteEvent(id);
        await loadEvents();
    };

    const handleInactiveEvent = async (id) => {
    await setInactiveEvent(id);
    await loadEvents();
};

    const handleSearch = (searchResults) => {
        setEvents(searchResults);
    };

    const handleEditEvent = (event) => {
        setEventUpdateId(event.id);
        setName(event.name);
        setDate(event.date.substring(0, 16));
        setDescription(event.description);
        setPlaceId(event.placeId);
    };

    return (
        <div className="manage-events">
            <h1>Manage Events</h1>
            <h2>Add Event</h2>
            <form onSubmit={handleFormSubmit}>
                <input type="name" required placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
                <input type="datetime-local" required value={date} onChange={(e) => setDate(e.target.value)} />
                <input type="text" required placeholder="Description" value={description} onChange={(e) => setDescription(e.target.value)} />
                <select value={placeId} onChange={(e) => setPlaceId(e.target.value)}>
                    <option value="">Choose Place</option>
                    {places.map(place => (
                        <option key={place.id} value={place.id} > {place.name}</option>
                    ))}
                </select>
                <button type="submit"> Add/Update Event</button>
            </form>

            <h2>Events</h2>
            <SearchForm onSearch={handleSearch} />
            {events.map(event => (
                <div key={event.id}>
                    <p>{event.name}</p>
                    <p>{event.date}</p>
                    <button onClick={() => handleDeleteEvent(event.id)}> Delete </button>
                    <button onClick={() => handleEditEvent(event)}>Edit </button>
                    <button onClick={() => handleInactiveEvent(event.id)}>Inactive</button>
                </div>
            ))}
        </div>
    );
};

export default ManageEventsPage;
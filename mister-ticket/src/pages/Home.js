import React, { useState, useEffect } from 'react';
import '../styles/styles.css';
import { getAllEvents } from '../services/booking-api';
import EventList from '../components/event-list';
import SearchForm from '../components/search-form';

const HomePage = () => {
    const [events, setEvents] = useState([]);

    useEffect(() => {

        const loadEvents = async () => {
            try {
                const data = await getAllEvents();
                setEvents(data);
            }
            catch (error) {
                console.error("Could not load events");
            }
        };

        loadEvents();

    }, []);
    const handleSearch = (searchResults) => {
        setEvents(searchResults);
    };

    return (
        <div>
            <SearchForm onSearch={handleSearch} />
            <EventList events={events} />
        </div>
    );
};

export default HomePage;
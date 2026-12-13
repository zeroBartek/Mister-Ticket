import React, { useState } from 'react';
import '../styles/styles.css';
import { searchEvents } from '../services/booking-api';

const SearchForm = ({ onSearch}) => {
    const [name, setName] = useState('');
    const [date, setDate] = useState('');

    const handleSearch = async (e) => {
        e.preventDefault();
        const response = await searchEvents(name,date);
        onSearch(response);
    };
    return (
        <form className='search-form' onSubmit={handleSearch}>
            <input type="text" placeholder='Name' value={name} onChange={(e) => setName(e.target.value)}/>
            <input type="date" placeholder='Date' value={date} onChange={(e) => setDate(e.target.value)}/>
            <button type="submit"> Search </button>
        </form>
    )
};

export default SearchForm;
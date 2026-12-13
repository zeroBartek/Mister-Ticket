import React, { useEffect, useState } from "react";
import { getAllPlaces, addPlace, updatePlace, deletePlace } from "../services/booking-api";
import { useNavigate } from "react-router-dom";

const ManagePlacesPage = () => {
    const [places, setPlaces] = useState([]);
    const [name, setName] = useState("");
    const [capacity, setCapacity] = useState("");
    const [placeUpdateId, setPlaceUpdateId] = useState(null);
    const navigate = useNavigate();


    const loadPlaces = async () => {
        const data = await getAllPlaces();
        setPlaces(data);
    };

    useEffect(() => {
        loadPlaces();
    }, []);

    const handleSubmit = async (e) => {
        e.preventDefault();

        let id = 0;

        if (placeUpdateId !== null) {
            id = placeUpdateId;
        }

        const place = {
            id: id,
            name: name,
            capacity: Number(capacity)
        };

        if (placeUpdateId === null) {
            await addPlace(place);
        }
        else {
            await updatePlace(place);
        }

        await loadPlaces();
        setPlaceUpdateId(null);
        setName("");
        setCapacity("");
    };

    const handleEditPlace = (place) => {
        setPlaceUpdateId(place.id);
        setName(place.name);
        setCapacity(place.capacity);
    };

    const handleDeletePlace = async (id) => {
        await deletePlace(id);
        await loadPlaces();
    };

    return (
        <div className="manage-places">
            <h1>Manage Places</h1>
            <form onSubmit={handleSubmit}>
                <input type="name" required placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
                <input type="number" required placeholder="Capacity" value={capacity} onChange={(e) => setCapacity(e.target.value)} />
                <button type="submit">Add/Update Place</button>
            </form>

            <h2>Places</h2>
            {places.map(place => (
                <div className="place-card" key={place.id}>
                    <p>Name: {place.name}</p>
                    <p>Capacity: {place.capacity}</p>
                    <button onClick={() => handleEditPlace(place)}> Edit</button>
                    <button onClick={() => handleDeletePlace(place.id)}>Delete</button>
                    <button onClick={() => navigate("/management/place/" + place.id + "/zones")}>Manage Zones</button>
                </div>
            ))}
        </div>
    );
}

export default ManagePlacesPage;
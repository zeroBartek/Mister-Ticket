import React, { useCallback, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getZones, addZone, deleteZone } from "../services/booking-api";

const ManageZonesPage = () => {

    const { placeId } = useParams();
    const [zones, setZones] = useState([]);
    const [name, setName] = useState("");
    const [price, setPrice] = useState("");
    const [color, setColor] = useState("#ffffff");
    const [rows, setRows] = useState("");
    const [seatsPerRow, setSeatsPerRow] = useState("");

    const loadZones = useCallback(async () => {
        const data = await getZones(placeId);
        setZones(data);
    }, [placeId]);

    useEffect(() => {
        loadZones();
    }, [loadZones]);


    const handleSubmit = async (e) => {
        e.preventDefault();

        const zone = {
            name: name,
            price: Number(price),
            color: color,
            rows: Number(rows),
            seatsPerRow: Number(seatsPerRow),
            placeId: Number(placeId)
        };
        try {
            await addZone(zone);
            await loadZones();

            setName("");
            setPrice("");
            setColor("#ffffff");
            setRows("");
            setSeatsPerRow("");
        } catch (error) {
            alert("Could not add zone. Check place capacity");
        }
    };

    const handleDelete = async (id) => {
        try {
            await deleteZone(id);
            await loadZones();
        } catch (error) {
            alert("Could not delete zone.");
        }

    };

    return (
        <div className="manage-zones">
            <h1>Manage Zones</h1>
            <form onSubmit={handleSubmit}>
                <input type="name" required placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
                <input type="number" required placeholder="Price" value={price} onChange={(e) => setPrice(e.target.value)} />
                <input type="color" value={color} onChange={(e) => setColor(e.target.value)} />
                <input type="number" required placeholder="Rows" value={rows} onChange={(e) => setRows(e.target.value)} />
                <input type="number" required placeholder="Seats per row" value={seatsPerRow} onChange={(e) => setSeatsPerRow(e.target.value)} />
                <button type="submit">Add Zone</button>
            </form>
            <h2>Zones</h2>
            {zones.map(zone => (
                <div className="zone-card" key={zone.id}>
                    <h3>
                        <span className="zone-color" style={{ backgroundColor: zone.color }}>{zone.name}</span>
                    </h3>
                    <p>Price: {zone.price} €</p>
                    <p>Rows: {zone.rows}</p>
                    <p>Seats per row: {zone.seatsPerRow} </p>
                    <p>Capacity: {zone.rows * zone.seatsPerRow} </p>
                    <button onClick={() => handleDelete(zone.id)} > Delete </button>
                </div>
            ))}

        </div>
    );
};

export default ManageZonesPage;
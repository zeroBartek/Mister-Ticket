import '../styles/styles.css';
import { useNavigate } from 'react-router-dom';



const EventList = ({events}) => {
    const navigate = useNavigate();

    const handleButtonBook = (eventId) => {
        const token = localStorage.getItem("accessToken");

        if (token == null) {
            navigate("/login");
            return;
        }else {
            navigate("/event/" + eventId);
        } 
    };

    return (
        <div>
            <h2> Available Events</h2>
            {events.map(event => (
                <div className='event-card' key={event.id}>
                    <p>Name: {event.name}</p>
                    <p>Event Date: {event.date}</p>
                    <button className='book-btn' onClick={()=> handleButtonBook(event.id)}>Book</button>
                </div>
            ))}
        </div>
    );
};

export default EventList;
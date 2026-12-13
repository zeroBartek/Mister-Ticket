import axios from 'axios';

const API_BASE_URL = 'http://localhost:5213';

const getAuthConfig = () => {
    const token = localStorage.getItem("accessToken");

    return {
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        }
    };
};

export const searchEvents = async(name,date) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/search?name=${name}&date=${date}`,getAuthConfig());
        return response.data;
    } catch (error) {
        console.error("Error searching events", error.response?.data);
        throw error;
    }
};

export const getEvent = async (id) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/event/${id}`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error getting event " + id,error.response?.data);
        throw error;
    }
};

export const bookSeats = async(eventId, eventSeatIds) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/booking`,{eventId,eventSeatIds}, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error booking seats events", error.response?.data);
        throw error;
    }
};

export const payBooking = async(reservationId) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/reservation/${reservationId}/pay`,{},getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error payment", error.response?.data);
        throw error;
    }
};
export const cancelBooking = async(reservationId) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/reservation/${reservationId}/cancel`,{},getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error canceling reservation", error.response?.data);
        throw error;
    }
};


export const getAllEvents = async() => {
    try {
        const response = await axios.get(`${API_BASE_URL}/events`, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error getting events", error.response?.data);
        throw error;
    }
};

export const updateEvent = async(event) => {
    try {
        const response = await axios.put(`${API_BASE_URL}/event/update`,event, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error updating event", error.response?.data);
        throw error;
    }
};

export const addEvent = async(event) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/event/add`,event, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error adding event", error.response?.data);
        throw error;
    }
};

export const deleteEvent = async(id) => {
    try {
        const response = await axios.delete(`${API_BASE_URL}/event/delete/${id}`, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error deleting event", error.response?.data);
        throw error;
    }
};

export const getAllPlaces = async () => {
    try {
        const response = await axios.get(`${API_BASE_URL}/places`,getAuthConfig());
        return response.data;
    } catch (error) {
        console.error("Error getting all places", error.response?.data);
        throw error;
    }

};

export const addPlace = async(place) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/place/add`,place, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error adding place", error.response?.data);
        throw error;
    }
};

export const updatePlace = async(place) => {
    try {
        const response = await axios.put(`${API_BASE_URL}/place/update`,place, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error updating place", error.response?.data);
        throw error;
    }
};

export const deletePlace = async(id) => {
    try {
        const response = await axios.delete(`${API_BASE_URL}/place/delete/${id}`, getAuthConfig());
        return response.data;

    } catch (error) {
        console.error("Error deleting place", error.response?.data);
        throw error;
    }
};

export const login = async (email,password) => {
    try {
        const config = {
            headers: {
                "Content-Type": "application/json",
            }
        };
        const response = await axios.post(`${API_BASE_URL}/Auth/login`,{email,password}, config);

        localStorage.setItem("accessToken", response.data.accessToken);
        localStorage.setItem("refreshToken", response.data.refreshToken);  
        return response.data;

    } catch (error) {
        console.error("Error login", error.response?.data);
        throw error;
    }
};

export const register = async (name,email,password) => {
    try {
        const config = {
            headers: {
                "Content-Type": "application/json",
            }
        };
        const response = await axios.post(`${API_BASE_URL}/Auth/register`,{name,email,password}, config);
        return response.data;

    } catch (error) {
        console.error("Error register", error.response?.data);
        throw error;
    }
};

export const logout = () => {
        localStorage.removeItem("accessToken");
        localStorage.removeItem("refreshToken");

};

export const getEventSeats = async (id) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/event/${id}/seats`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error getting seats", error.response?.data);
        throw error;
    }
};

export const getHistoryReservation = async () => {
    try {
        const response = await axios.get(`${API_BASE_URL}/reservations/history`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error getting history reservation", error.response?.data);
        throw error;
    }
};

export const getQRCode = async (reservationId) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/reservation/${reservationId}/qr`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error getting qr code", error.response?.data);
        throw error;
    }
};

export const getPDFTicket = async (reservationId) => {
    try {
        const token = localStorage.getItem("accessToken");
        const config = {
            headers: {
                "Authorization": `Bearer ${token}`
            },
            responseType: "blob" //pour le pdf 
        };

        const response = await axios.get(`${API_BASE_URL}/reservation/${reservationId}/ticket`,config);
        return response.data;
    }
    catch (error) {
        console.error("Error getting ticket.pdf", error.response?.data);
        throw error;
    }
};

export const getDashboard = async (eventId) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/dashboard/${eventId}`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error loading dashboard", error.response?.data);
        throw error;
    }
};

export const changePassword = async (currentPassword,newPassword) => {
    try {
        const response = await axios.post(`${API_BASE_URL}/Auth/change-password`,{currentPassword, newPassword},getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error changing password",error.response?.data);
        throw error;
    }
};

export const getZones = async (placeId) => {
    try {
        const response = await axios.get(`${API_BASE_URL}/place/${placeId}/zones`, getAuthConfig());
        return response.data;
    } catch (error) {
        console.error("Error getting zones",error.response?.data);
        throw error;
    }
};

export const addZone = async (zone) => {
    try {
        await axios.post(`${API_BASE_URL}/zone/add`,zone,getAuthConfig());
    } catch (error) {
        console.error("Error adding zone",error.response?.data);
        throw error;
    }
};

export const deleteZone = async (id) => {
    try {
        await axios.delete(`${API_BASE_URL}/zone/delete/${id}`, getAuthConfig());
    } catch (error) {
        console.error("Error deleting zone",error.response?.data);
        throw error;
    }
};

export const getAllEventsForDashboard = async () => {
    try {
        const response = await axios.get(`${API_BASE_URL}/dashboard/events`,getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Could not load dashboard events");
        throw error;
    }
};

export const setInactiveEvent = async (id) => {
    try {
        const response = await axios.put(`${API_BASE_URL}/event/inactive/${id}`,{}, getAuthConfig());
        return response.data;
    }
    catch (error) {
        console.error("Error inactiving event", error.response?.data);
        throw error;
    }
};




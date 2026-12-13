import '../styles/styles.css';
import { useNavigate } from 'react-router-dom';
import { jwtDecode } from "jwt-decode";

const ManagementPage = () => {

    const navigate = useNavigate();
    const token = localStorage.getItem("accessToken");

    if (token == null) {
    return navigate("/login");
    }
    
    const decodeToken = jwtDecode(token);

    const role = decodeToken[
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
    ];

    if (role !== "Admin" && role !== "Organizer") {
        return navigate("/home");
    }

    return (
        <div className="management-page">

            <h1>Management Panel</h1>

            {(role === "Organizer" || role === "Admin") && (
                <div>
                    <button onClick={() => navigate("/management/events")}>Manage Events</button>
                    <button onClick={() => navigate("/management/dashboard")}>Dashboard</button>
                </div>
            )}

            {role === "Admin" && (
                <button onClick={() => navigate("/management/places")}>Manage Places</button>
            )}

        </div>
    );
};

export default ManagementPage;
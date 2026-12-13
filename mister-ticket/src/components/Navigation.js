
import React from "react";
import { Link } from "react-router-dom";
import { jwtDecode } from "jwt-decode";

const Nav = () => {
    const token = localStorage.getItem("accessToken");

    let accountLink = <Link to="/login">Login</Link>;
    let adminlink = null;

    if (token) {
        try {
            const decodeToken = jwtDecode(token);

            const role = decodeToken[
                "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
            ];

            accountLink = <Link to="/user">My Account</Link>;

            if (role === "Admin" || role === "Organizer") {
                adminlink = <Link to="/management">Admin Panel</Link>;
            }
        }
        catch (error) {
            console.error("Invalid access token:", error);
            localStorage.removeItem("accessToken");
        }
    }

    return (
        <nav className="navbar navbar-dark bg-dark">
            <Link className="navbar-brand" to="/home">
                Home
            </Link>

            <div className="navbar-right">
                {adminlink}
                {accountLink}
            </div>
        </nav>
    );
};

export default Nav;

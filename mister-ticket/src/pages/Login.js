import React, { useState } from 'react';
import '../styles/styles.css';
import { login } from '../services/booking-api';
import { Link, useNavigate } from 'react-router-dom';

const LoginPage = () => {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const navigate = useNavigate();

    const handleLogin = async (e) => {
        e.preventDefault();
        try {
            await login(email, password);
            navigate("/home");
        }
        catch (error) {
            alert("Incorrect email or password");
        }
    };

    return (
        <form className="login-form" onSubmit={handleLogin}>
            <h1>Please Sign In</h1>
            <input type="email" placeholder="Email address" required value={email} onChange={(e) => setEmail(e.target.value)} />
            <input type="password" placeholder="Password" required value={password} onChange={(e) => setPassword(e.target.value)} />
            <button type="submit">Sign in</button>
            <Link to="/register">No Account? Register here</Link>
        </form>
    );
};

export default LoginPage;
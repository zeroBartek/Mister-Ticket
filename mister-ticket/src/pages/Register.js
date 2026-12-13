import React, { useState } from 'react';
import '../styles/styles.css';
import { register } from '../services/booking-api';
import { Link, useNavigate } from 'react-router-dom';

const RegisterPage = () => {
    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const navigate = useNavigate();

    const handleRegister = async (e) => {
        e.preventDefault();
        try {
            await register(name, email, password);
            alert("Account created successfully!");
            navigate("/login");
        }
        catch (error) {
            alert("Could not create account, try again.");
        }
    };
    return (
        <form className="register-form" onSubmit={handleRegister}>
            <h1>Create Account</h1>
            <input type="name" placeholder="Your Name" required value={name} onChange={(e) => setName(e.target.value)} />
            <input type="email" placeholder="Email address" required value={email} onChange={(e) => setEmail(e.target.value)} />
            <input type="password" placeholder="Password" required value={password} onChange={(e) => setPassword(e.target.value)} />
            <button type="submit">Register</button>
            <Link to="/login">You have already an Account? Sign in here</Link>
        </form>
    );
};

export default RegisterPage;
import React, { useState } from "react";
import { useParams } from "react-router-dom";
import { payBooking, cancelBooking } from "../services/booking-api";

const PaymentPage = () => {

    const { reservationId } = useParams();
    const [paymentMethod, setPaymentMethod] = useState("");
    const [cardNumber, setCardNumber] = useState("");
    const [cardName, setCardName] = useState("");
    const [expiryDate, setExpiryDate] = useState("");
    const [cvv, setCvv] = useState("");
    const [paypalEmail, setPaypalEmail] = useState("");

    const pay = async () => {

        if (paymentMethod === "") {
            alert("Choose a payment method");
            return;
        }

        if (paymentMethod === "Card") {

            if (
                cardNumber === "" ||
                cardName === "" ||
                expiryDate === "" ||
                cvv === ""
            ) {
                alert("Complete card information");
                return;
            }
        }

        if (paymentMethod === "PayPal") {

            if (paypalEmail === "") {
                alert("Enter PayPal email");
                return;
            }
        }

        try {
            await payBooking(reservationId);
            alert("Thank you for your purchase! Your reservation is confirmed.");
        }
        catch (error) {
            alert("Payment failed or reservation already paid");
        }
    };


    const cancel = async () => {

        try {
            await cancelBooking(reservationId);
            alert("Reservation canceled");
        }
        catch (error) {
            alert("You have already paid or the reservation expired");
        }
    };


    return (
        <div className="payment-page">
            <h1>Payment</h1>
            <p>Reservation {reservationId}</p>
            <h2>Payment Method</h2>
            <div>
                <label>
                    <input type="radio" value="Card" checked={paymentMethod === "Card"} onChange={(e) => setPaymentMethod(e.target.value)} />
                    Credit Card
                </label>

                <label>
                    <input type="radio" value="PayPal" checked={paymentMethod === "PayPal"} onChange={(e) => setPaymentMethod(e.target.value)} />
                    PayPal
                </label>

                <label>
                    <input type="radio" value="QR" checked={paymentMethod === "QR"} onChange={(e) => setPaymentMethod(e.target.value)} />
                    QR Code
                </label>
            </div>

            {paymentMethod === "Card" && (
                <div>
                    <h3>Credit Card</h3>
                    <input type="text" placeholder="Card holder" value={cardName} onChange={(e) => setCardName(e.target.value)} />
                    <input type="text" placeholder="Card number" value={cardNumber} onChange={(e) => setCardNumber(e.target.value)} />
                    <input type="month" value={expiryDate} onChange={(e) => setExpiryDate(e.target.value)} />
                    <input type="text" placeholder="CVV" value={cvv} onChange={(e) => setCvv(e.target.value)} />
                </div>
            )}


            {paymentMethod === "PayPal" && (
                <div>
                    <h3>PayPal</h3>
                    <input type="email" placeholder="PayPal email" value={paypalEmail} onChange={(e) => setPaypalEmail(e.target.value)} />
                </div>
            )}


            {paymentMethod === "QR" && (
                <div>
                    <h3>QR Payment</h3>
                    <p> Scan this QR Code</p>
                    <div className="fake-qr">
                        QR CODE
                    </div>
                </div>
            )}

            <br />
            <button onClick={pay} disabled={paymentMethod === ""}>Pay</button>
            <button onClick={cancel}>Cancel</button>
        </div>
    );
};

export default PaymentPage;
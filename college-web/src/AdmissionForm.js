import React, { useState } from "react";
import axios from "axios";

function AdmissionForm() {
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [message, setMessage] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      // Connect to your .NET Backend here
      // Make sure the port (5198) matches your Swagger URL!
      await axios.post("http://localhost:5198/api/Admissions/apply", {
        name: name,
        email: email
      });
      setMessage("✅ Application Sent Successfully!");
      setName("");
      setEmail("");
    } catch (error) {
      console.error(error);
      setMessage("❌ Error connecting to server. Is the Backend running?");
    }
  };

  return (
    <div>
      <h3>📄 Student Admission Form</h3>
      <form onSubmit={handleSubmit}>
        <div className="mb-3">
          <label className="form-label">Full Name</label>
          <input 
            type="text" className="form-control" 
            value={name} onChange={(e) => setName(e.target.value)} required 
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Email Address</label>
          <input 
            type="email" className="form-control" 
            value={email} onChange={(e) => setEmail(e.target.value)} required 
          />
        </div>
        <button type="submit" className="btn btn-success w-100">Submit Application</button>
      </form>
      {message && <p className="mt-3 fw-bold text-center">{message}</p>}
    </div>
  );
}

export default AdmissionForm;
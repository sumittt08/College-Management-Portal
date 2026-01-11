import React, { useState } from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import AdmissionForm from "./AdmissionForm";
import AdminDashboard from "./AdminDashboard";

function App() {
  const [view, setView] = useState("home"); // 'home', 'student', 'admin'

  return (
    <div className="container mt-5">
      <h1 className="text-center mb-4">🎓 College Management Portal</h1>

      {/* Navigation Buttons */}
      <div className="d-flex justify-content-center gap-3 mb-5">
        <button className="btn btn-primary" onClick={() => setView("student")}>
          Student Admission
        </button>
        <button className="btn btn-dark" onClick={() => setView("admin")}>
          Admin Dashboard
        </button>
      </div>

      {/* Main Content Area */}
      <div className="card p-4 shadow">
        {view === "home" && <h3 className="text-center text-muted">Select a role above to begin.</h3>}
        {view === "student" && <AdmissionForm />}
        {view === "admin" && <AdminDashboard />}
      </div>
    </div>
  );
}

export default App;
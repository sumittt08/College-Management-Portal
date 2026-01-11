import React, { useState, useEffect } from "react";
import axios from "axios";

function AdminDashboard() {
  const [students, setStudents] = useState([]);

  // This runs automatically when the page loads
  useEffect(() => {
    loadPendingStudents();
  }, []);

  const loadPendingStudents = async () => {
    try {
      // Make sure this port matches your Backend (5198)
      const res = await axios.get("http://localhost:5198/api/Admissions/pending");
      setStudents(res.data);
    } catch (error) {
      console.error("Error loading students:", error);
    }
  };

  const approveStudent = async (id) => {
    try {
      await axios.put(`http://localhost:5198/api/Admissions/approve/${id}`);
      alert("✅ Student Approved!");
      loadPendingStudents(); // Refresh the list
    } catch (error) {
      alert("❌ Failed to approve.");
    }
  };

  return (
    <div>
      <h3 className="text-center my-4">🔒 Pending Admissions</h3>
      
      {students.length === 0 ? (
        <div className="alert alert-info text-center">No pending applications.</div>
      ) : (
        <table className="table table-striped table-hover shadow-sm">
          <thead className="table-dark">
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Email</th>
              <th>Action</th>
            </tr>
          </thead>
          <tbody>
            {students.map((student) => (
              <tr key={student.id}>
                <td>{student.id}</td>
                <td>{student.name}</td>
                <td>{student.email}</td>
                <td>
                  <button 
                    className="btn btn-success btn-sm"
                    onClick={() => approveStudent(student.id)}
                  >
                    Approve ✅
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

export default AdminDashboard;
using Microsoft.AspNetCore.Mvc;
using CollegePortalAPI.Data;
using CollegePortalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegePortalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdmissionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdmissionsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Student Applies (POST: api/admissions/apply)
        [HttpPost("apply")]
        public async Task<IActionResult> Apply(Student student)
        {
            // Force default values
            student.AdmissionStatus = "Pending";
            student.Role = "Student";

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // 2. Admin sees Pending list (GET: api/admissions/pending)
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var pendingStudents = await _context.Students
                .Where(s => s.AdmissionStatus == "Pending")
                .ToListAsync();
            return Ok(pendingStudents);
        }

        // 3. Admin Approves a student (PUT: api/admissions/approve/5)
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound("Student not found");

            student.AdmissionStatus = "Approved";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Student Approved Successfully!" });
        }
    }
}
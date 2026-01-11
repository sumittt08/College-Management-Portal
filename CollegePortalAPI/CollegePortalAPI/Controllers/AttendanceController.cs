using Microsoft.AspNetCore.Mvc;
using CollegePortalAPI.Data;
using CollegePortalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegePortalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/attendance/mark
        [HttpPost("mark")]
        public async Task<IActionResult> MarkAttendance(Attendance attendance)
        {
            attendance.Date = DateTime.Now; // Force current date
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Attendance Marked" });
        }

        // GET: api/attendance/report/1
        [HttpGet("report/{studentId}")]
        public async Task<IActionResult> GetReport(int studentId)
        {
            var records = await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .ToListAsync();
            return Ok(records);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using CollegePortalAPI.Data;
using CollegePortalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegePortalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MarksController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/marks/assign
        [HttpPost("assign")]
        public async Task<IActionResult> AssignMark(Mark mark)
        {
            _context.Marks.Add(mark);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Marks Assigned" });
        }

        // GET: api/marks/view/1
        [HttpGet("view/{studentId}")]
        public async Task<IActionResult> GetMarks(int studentId)
        {
            var marks = await _context.Marks
                .Where(m => m.StudentId == studentId)
                .ToListAsync();
            return Ok(marks);
        }
    }
}
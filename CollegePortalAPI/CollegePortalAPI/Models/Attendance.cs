namespace CollegePortalAPI.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; } // This links to the Student table
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}
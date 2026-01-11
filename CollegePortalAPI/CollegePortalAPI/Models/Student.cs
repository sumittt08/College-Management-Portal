namespace CollegePortalAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // This will be "Pending" or "Approved"
        public string AdmissionStatus { get; set; } = "Pending";

        // This will be "Student", "Teacher", or "Admin"
        public string Role { get; set; } = "Student";
    }
}
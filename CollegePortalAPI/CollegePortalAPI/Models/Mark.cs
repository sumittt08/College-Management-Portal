namespace CollegePortalAPI.Models
{
    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; } // This links to the Student table
        public string SubjectName { get; set; } = string.Empty;
        public int Score { get; set; }
    }
}
namespace CMCS.Models
{
    public enum UserRole
    {
        Lecturer,
        Coordinator,
        AcademicManager
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; } 
        public UserRole Role { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }  
    }
}

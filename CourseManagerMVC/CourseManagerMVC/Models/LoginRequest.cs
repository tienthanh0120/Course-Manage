namespace CourseManagerMVC.Models
{
    public class LoginRequest
    {
        public string AccountName { get; set; } = null!;
        public string AccountPassword { get; set; } = null!;
    }

    public class UserResponse
    {
        public int AccountId { get; set; }
        public string UserName { get; set; } = null!;
        
        public int UserRole { get; set; }
    }
}

namespace ST10378422_PROG6212_POE.Models
{
    public class Staff
    {
        public int StaffId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? PhoneNumber { get; set; }
        public string? Role { get; set; }
        public string? Password { get; set; }
    }
}

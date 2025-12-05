namespace ST10378422_PROG6212_POE.Models
{
    public class Lecturer
    {
        public int LecturerId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Gender { get; set; }

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Password { get; set; }

        public virtual ICollection<LecturerClaim> LecturerClaims { get; set; } = new List<LecturerClaim>();
    }
}

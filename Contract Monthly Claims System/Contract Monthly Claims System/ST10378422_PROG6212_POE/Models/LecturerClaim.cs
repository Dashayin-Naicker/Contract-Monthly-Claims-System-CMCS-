using System.Reflection.Metadata;
using System.Security.Claims;

namespace ST10378422_PROG6212_POE.Models
{
    // Represents a claim submitted by a lecturer for reimbursement or payment
    public class LecturerClaim
    {
        // Unique identifier for the lecturer claim
        public int LecturerClaimId { get; set; }

        // Foreign key reference to the Lecturer who submitted the claim (nullable if not assigned)
        public int? LecturerId { get; set; }

        // Number of hours worked by the lecturer for which the claim is being submitted
        public decimal HoursWorked { get; set; }

        // Hourly rate for the lecturer's services (should be a positive value)
        public decimal HourlyRate { get; set; }

        // Total amount for the claim, calculated as HoursWorked * HourlyRate (nullable to allow for uncalculated claims)
        public decimal? TotalAmount { get; set; }

        // Additional notes provided by the lecturer regarding the claim (nullable if not provided)
        public string? AdditionalNotes { get; set; }

        // Date when the claim is submitted (nullable to accommodate claims submitted without a date)
        public DateTime? ClaimDate { get; set; }

        // Foreign key reference to the Document associated with the claim (nullable if no document is uploaded)
        public int? DocumentId { get; set; }

        // Collection of ClaimApproval entities associated with this lecturer claim (initialized to an empty list)
        public virtual ICollection<ClaimApproval> ClaimApprovals { get; set; } = new List<ClaimApproval>();

        // Navigation property to the Document associated with the claim (nullable if no document is uploaded)
        public virtual Document? Document { get; set; }

        // Navigation property to the Lecturer who submitted the claim (nullable if the lecturer is not found)
        public virtual Lecturer? Lecturer { get; set; }
    }
}


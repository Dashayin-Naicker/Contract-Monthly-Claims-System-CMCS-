namespace ST10378422_PROG6212_POE.Models
{
    // Represents the approval status of a lecturer's claim
    public class ClaimApproval
    {
        // Unique identifier for the claim approval entry
        public int ClaimApprovalId { get; set; }

        // Foreign key reference to the associated LecturerClaim (nullable if not assigned)
        public int? LecturerClaimId { get; set; }

        // Name of the person who approved or rejected the claim (nullable if not specified)
        public string? ApprovedBy { get; set; }

        // Status of the approval; default is "Pending" (can be "Approved" or "Rejected")
        public string ApprovalStatus { get; set; } = "Pending";

        // Date when the claim was approved or rejected (nullable to accommodate unapproved claims)
        public DateTime? ApprovalDate { get; set; }

        // Navigation property to the associated LecturerClaim (nullable if the claim is not found)
        public virtual LecturerClaim? Claim { get; set; }
    }
}

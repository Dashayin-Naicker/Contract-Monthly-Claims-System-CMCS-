using ST10378422_PROG6212_POE.Models;

namespace ST10378422_PROG6212_POE.Interface
{
    // Interface for validating the approval of Lecturer Claims.
    // This interface ensures that any claim approval logic follows the Validate method signature.
    public interface IClaimApprovalValidator
    {
        // Validates the LecturerClaim object to check if it meets all necessary approval criteria.
        // Returns a boolean indicating if the validation passed, and a list of validation errors if any.
        // 
        // Parameters:
        //  - claim: The LecturerClaim that is being validated.
        //  - validationErrors: A list that will contain any validation errors if validation fails.
        // 
        // Returns:
        //  - bool: True if the claim passes validation, false otherwise.
        bool Validate(LecturerClaim claim, out List<string> validationErrors);
    }
}


using FluentValidation;
using ST10378422_PROG6212_POE.Controllers;
using ST10378422_PROG6212_POE.Interface;
using ST10378422_PROG6212_POE.Models;

namespace ST10378422_PROG6212_POE.Services
{
    // The ClaimApprovalValidator class implements the IClaimApprovalValidator interface.
    // It provides validation logic for LecturerClaim objects based on various rules.
    public class ClaimApprovalValidator : IClaimApprovalValidator
    {
        // Validates the LecturerClaim object to check if it meets the necessary approval criteria.
        // It also returns a list of validation errors (if any) that can be shown to the user.
        // 
        // Parameters:
        //  - claim: The LecturerClaim object to validate.
        //  - validationErrors: A list that will contain any validation errors if validation fails.
        // 
        // Returns:
        //  - bool: Returns true if the claim is valid, false if there are validation errors.
        public bool Validate(LecturerClaim claim, out List<string> validationErrors)
        {
            // Initialize the validation errors list to collect any validation issues.
            validationErrors = new List<string>();

            // Validate HoursWorked field.
            // Check if HoursWorked is within a valid range (greater than 0 and not exceeding 160 hours).
            if (claim.HoursWorked <= 0)
            {
                validationErrors.Add("Hours worked must be greater than zero.");
            }
            else if (claim.HoursWorked > 160)
            {
                validationErrors.Add("Hours worked cannot exceed 160 hours in a month.");
            }

            // Validate HourlyRate field.
            // Check if the HourlyRate is greater than 0 and falls within a reasonable range (between 10 and 300 units).
            if (claim.HourlyRate <= 0)
            {
                validationErrors.Add("Hourly rate must be greater than zero.");
            }
            else if (claim.HourlyRate < 10 || claim.HourlyRate > 300)
            {
                validationErrors.Add("Hourly rate must be between 10 and 300 units.");
            }

            // Validate TotalAmount field.
            // Ensure the total amount (calculated by HoursWorked * HourlyRate) does not exceed 50,000 units.
            var totalAmount = claim.HoursWorked * claim.HourlyRate;
            if (totalAmount > 50000)
            {
                validationErrors.Add("Total amount cannot exceed 50,000 units.");
            }

            // Validate ClaimDate field.
            // Check if the claim date is not in the future or older than 30 days.
            if (claim.ClaimDate == null || claim.ClaimDate > DateTime.Now)
            {
                validationErrors.Add("Claim date is invalid or in the future.");
            }
            else if (claim.ClaimDate < DateTime.Now.AddDays(-30))
            {
                validationErrors.Add("Claim date cannot be older than 30 days.");
            }

            // Require additional notes for claims exceeding 5,000 units.
            // If the total amount is greater than 5,000, the claim must include additional notes.
            if (totalAmount > 5000 && string.IsNullOrWhiteSpace(claim.AdditionalNotes))
            {
                validationErrors.Add("Additional notes are required for claims over 5,000 units.");
            }

            // Require a document for claims exceeding 3,000 units.
            // If the total amount is greater than 3,000, a supporting document must be provided.
            if (totalAmount > 3000 && claim.Document == null)
            {
                validationErrors.Add("A supporting document is required for claims over 3,000 units.");
            }

            // Return true if there are no validation errors, otherwise return false.
            return validationErrors.Count == 0;
        }
    }
}




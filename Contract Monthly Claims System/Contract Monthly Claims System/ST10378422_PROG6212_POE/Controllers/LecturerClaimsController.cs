using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Models;
using System.Diagnostics;

namespace ST10378422_PROG6212_POE.Controllers
{
    public class LecturerClaimsController : Controller
    {
        private readonly ContractClaimsContext _context;

        // Constructor to initialize the database context
        public LecturerClaimsController(ContractClaimsContext context)
        {
            _context = context;
        }

        // GET: Displays a form to submit a new lecturer claim
        public IActionResult LecturerClaim()
        {
            // Populate a drop-down list of lecturers (LecturerId, FirstName)
            //Will be used for the Login Functionality for Part 3
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "LecturerId", "FirstName");
            return View();
        }

        // POST: Handles the submission of a new lecturer claim
        [HttpPost]
        [ValidateAntiForgeryToken]  // Protects against cross-site request forgery (CSRF) attacks
        public async Task<IActionResult> LecturerClaim([Bind("LecturerClaimId,LecturerId,HoursWorked,HourlyRate,AdditionalNotes,ClaimDate")] LecturerClaim lecturerClaim, IFormFile uploadedDocument)
        {
            // Validate the claim model
            if (ModelState.IsValid)
            {
                // Calculate the total amount for the claim based on hours worked and hourly rate
                lecturerClaim.TotalAmount = lecturerClaim.HoursWorked * lecturerClaim.HourlyRate;

                // Check if a document is uploaded
                if (uploadedDocument != null && uploadedDocument.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".xlsx", ".docx" };  // Allowed file extensions
                    var fileExtension = Path.GetExtension(uploadedDocument.FileName).ToLower();

                    // Validate file extension
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        // Add an error message if the file is not allowed
                        ModelState.AddModelError("uploadedDocument", "Only PDF, XLSX, and DOCX files are allowed.");
                        ViewData["LecturerId"] = new SelectList(_context.Lecturers, "LecturerId", "FirstName", lecturerClaim.LecturerId);
                        return View(lecturerClaim);
                    }

                    // Create a new Document object to store the uploaded file's details
                    var document = new Document
                    {
                        FileName = Path.GetFileName(uploadedDocument.FileName),  // File name
                        FileType = uploadedDocument.ContentType,  // File type (MIME)
                        UploadDate = DateTime.Now,  // Upload date
                        DocumentData = await GetBytesFromFormFile(uploadedDocument),  // Convert file to byte array
                        UploadedBy = User.Identity?.Name ?? "Anonymous"  // Handle cases where User.Identity.Name is null
                    };

                    // Add the document to the database
                    _context.Documents.Add(document);
                    await _context.SaveChangesAsync();

                    // Assign the uploaded document's ID to the lecturer claim
                    lecturerClaim.DocumentId = document.DocumentId;
                }

                // Add the lecturer claim to the database
                _context.Add(lecturerClaim);
                await _context.SaveChangesAsync();

                // Create a new ClaimApproval entry with 'Pending' status for the newly submitted claim
                var claimApproval = new ClaimApproval
                {
                    LecturerClaimId = lecturerClaim.LecturerClaimId,  // Link the claim approval to the submitted claim
                    ApprovalStatus = "Pending",  // Default status is 'Pending'
                    ApprovedBy = null,  // No approver yet
                    ApprovalDate = null  // No approval date yet
                };

                // Add the pending claim approval to the database
                _context.ClaimApprovals.Add(claimApproval);
                await _context.SaveChangesAsync();

                // Redirect the user to the Home page after successful submission
                return RedirectToAction("Index", "Home");
            }

            // Repopulate the lecturer drop-down list if there is a validation error
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "LecturerId", "LecturerId", lecturerClaim.LecturerId);
            return View(lecturerClaim);
        }

        // Helper method to convert IFormFile (uploaded file) to a byte array for storage in the database
        private async Task<byte[]> GetBytesFromFormFile(IFormFile formFile)
        {
            using (var memoryStream = new MemoryStream())
            {
                // Copy file data to memory stream
                await formFile.CopyToAsync(memoryStream);
                // Return file data as a byte array
                return memoryStream.ToArray();
            }
        }

        // GET: Displays a document in the browser (PDF or image) or offers it for download (other file types)
        public async Task<IActionResult> ViewDocument(int id)
        {
            // Retrieve the document from the database based on its ID
            var document = await _context.Documents.FindAsync(id);

            // If document or document data is null, return a 404 Not Found response
            if (document == null || document.DocumentData == null)
            {
                return NotFound();
            }

            string contentType = document.FileType;
            // If the file is a PDF or image, return it directly for rendering in the browser
            if (contentType == "application/pdf" || contentType.StartsWith("image/"))
            {
                return File(document.DocumentData, contentType);
            }

            // For other file types, prompt the user to download the file
            return File(document.DocumentData, contentType, document.FileName);
        }

        // Error handling method to display an error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Return the error view with a traceable request ID
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}


using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Models;
using System.Diagnostics;

public class ClaimsOverviews : Controller
{
    private readonly ContractClaimsContext _context;

    public ClaimsOverviews(ContractClaimsContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult ClaimsOverview()
    {
        // Fetch only the claims that have been approved
        var approvedClaims = _context.LecturerClaims
            .Include(lc => lc.Lecturer)
            .Include(lc => lc.Document)
            .Include(lc => lc.ClaimApprovals) // Include ClaimApprovals for approval details
            .Where(lc => lc.ClaimApprovals
                .Any(ca => ca.ApprovalStatus == "Approved")) // Filter to only approved claims
            .ToList();

        return View(approvedClaims);
    }

    [HttpGet]
    public IActionResult ViewGeneratedReport(int id)
    {
        // Fetch the LecturerClaim by ID and include necessary relations
        var lecturerClaim = _context.LecturerClaims
            .Include(lc => lc.Lecturer)
            .Include(lc => lc.ClaimApprovals)
            .FirstOrDefault(lc => lc.LecturerClaimId == id);

        if (lecturerClaim == null)
        {
            return NotFound("Claim not found.");
        }

        // Generate the PDF for the specific claim
        byte[] pdfData = GeneratePdf(new[] { lecturerClaim });

        // Return the generated PDF to be displayed in the browser
        return File(pdfData, "application/pdf");
    }

    [HttpGet]
    public IActionResult DownloadGeneratedReport(int id)
    {
        // Fetch the LecturerClaim by ID and include necessary relations
        var lecturerClaim = _context.LecturerClaims
            .Include(lc => lc.Lecturer)
            .Include(lc => lc.ClaimApprovals)
            .FirstOrDefault(lc => lc.LecturerClaimId == id);

        if (lecturerClaim == null)
        {
            return NotFound("Claim not found.");
        }

        // Generate the PDF for the specific claim
        byte[] pdfData = GeneratePdf(new[] { lecturerClaim }); // Pass the LecturerClaim directly

        // Return the generated PDF as a downloadable file
        return File(pdfData, "application/pdf", $"ClaimReport_{id}.pdf");
    }

    private byte[] GeneratePdf(IEnumerable<LecturerClaim> claims)
    {
        using (var memoryStream = new MemoryStream())
        {
            // Initialize the PDF writer and document
            PdfWriter writer = new PdfWriter(memoryStream);
            PdfDocument pdf = new PdfDocument(writer);
            iText.Layout.Document document = new iText.Layout.Document(pdf);

            // Title and Header Section
            document.Add(new Paragraph("Claim Report")
                .SetBold()
                .SetFontSize(20)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

            document.Add(new Paragraph($"Generated on: {DateTime.Now}")
                .SetFontSize(10)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

            document.Add(new Paragraph("\n"));

            // Add a table with headers
            Table table = new Table(6)  // 6 columns
                .UseAllAvailableWidth();

            table.AddHeaderCell("Claim ID");
            table.AddHeaderCell("Lecturer Name");
            table.AddHeaderCell("Total Amount");
            table.AddHeaderCell("Claim Date");
            table.AddHeaderCell("Approved By");
            table.AddHeaderCell("Approval Date");

            // Iterate through each claim to add rows to the table
            foreach (var claim in claims)
            {
                if (claim == null)
                {
                    continue;
                }

                table.AddCell(claim.LecturerClaimId.ToString());

                // Lecturer Name (First and Last Name)
                table.AddCell(claim.Lecturer != null
                    ? $"{claim.Lecturer.FirstName} {claim.Lecturer.LastName}"
                    : "Unknown Lecturer");

                // Total Amount (formatted as currency)
                table.AddCell(claim.TotalAmount.HasValue
                    ? claim.TotalAmount.Value.ToString("C")
                    : "N/A");

                // Claim Date (formatted as date)
                table.AddCell(claim.ClaimDate.HasValue
                    ? claim.ClaimDate.Value.ToString("yyyy-MM-dd")
                    : "N/A");

                // Approved By (from ClaimApprovals)
                table.AddCell(claim.ClaimApprovals != null && claim.ClaimApprovals.Any(ca => ca.ApprovalStatus == "Approved")
                    ? claim.ClaimApprovals.FirstOrDefault(ca => ca.ApprovalStatus == "Approved").ApprovedBy
                    : "N/A");

                // Approval Date (from ClaimApprovals)
                table.AddCell(claim.ClaimApprovals != null && claim.ClaimApprovals.Any(ca => ca.ApprovalStatus == "Approved")
                    ? claim.ClaimApprovals.FirstOrDefault(ca => ca.ApprovalStatus == "Approved").ApprovalDate?.ToString("yyyy-MM-dd")
                    : "N/A");
            }

            // Add the table to the document
            document.Add(table);

            // Closing the document after the content is added
            document.Close();

            // Return the PDF as byte array
            return memoryStream.ToArray();
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}



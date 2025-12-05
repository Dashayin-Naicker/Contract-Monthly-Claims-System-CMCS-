using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Data;

namespace ST10378422_PROG6212_POE.Controllers
{
    public class TrackClaimsController : Controller
    {
        // Dependency injection for the database context
        private readonly ContractClaimsContext _context;

        // Constructor to initialize the database context
        public TrackClaimsController(ContractClaimsContext context)
        {
            _context = context;
        }

        // GET: TrackClaim
        // Displays a view that allows tracking of claims and their approval statuses
        public async Task<IActionResult> TrackClaim()
        {
            // Populate a drop-down list for administrators to filter by 'ApprovedBy'
            //Will be used for the Login Functionality for Part 3
            ViewData["Admin"] = new SelectList(_context.ClaimApprovals, "ClaimApprovalId", "ApprovedBy");

            // Retrieve all claim approvals along with their related lecturer claim and lecturer details
            var contractClaimsContext = _context.ClaimApprovals
                .Include(c => c.Claim)  // Include related LecturerClaim entity
                .Include(c => c.Claim.Lecturer)  // Include details about the Lecturer (related to the claim)
                .ToListAsync();  // Execute the query asynchronously and return the result as a list

            // Pass the data to the view for rendering
            return View(await contractClaimsContext);
        }
    }
}




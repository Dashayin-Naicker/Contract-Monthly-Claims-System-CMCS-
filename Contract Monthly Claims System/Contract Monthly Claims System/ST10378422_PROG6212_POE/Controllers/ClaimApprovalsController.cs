using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Interface;
using ST10378422_PROG6212_POE.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace ST10378422_PROG6212_POE.Controllers
{
    public class ClaimApprovalsController : Controller
    {
        private readonly ContractClaimsContext _context;
        private readonly IClaimApprovalValidator _claimApprovalValidator;

        // Constructor that initializes the database context and validator
        public ClaimApprovalsController(ContractClaimsContext context, IClaimApprovalValidator claimApprovalValidator)
        {
            _context = context;
            _claimApprovalValidator = claimApprovalValidator;
        }

        // GET: Displays LecturerClaims that are pending approval 
        public async Task<IActionResult> ClaimApproval()
        {
            var pendingClaims = await _context.LecturerClaims
                .Include(l => l.Document)
                .Include(l => l.Lecturer)
                .Where(c => !_context.ClaimApprovals.Any(a => a.LecturerClaimId == c.LecturerClaimId && (a.ApprovalStatus == "Approved" || a.ApprovalStatus == "Rejected")))
                .ToListAsync();

            return View(pendingClaims);
        }

        // POST: Approve a claim based on the given claim ID
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var lecturerClaim = await _context.LecturerClaims.FindAsync(id);
            if (lecturerClaim == null) return NotFound();

            // Validate the claim using the injected validator
            if (!_claimApprovalValidator.Validate(lecturerClaim, out var validationErrors))
            {
                // If validation fails, add errors to the ModelState and return to the view
                foreach (var error in validationErrors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View("ClaimApproval", await _context.LecturerClaims.ToListAsync());
            }

            // Create a new ClaimApproval entry for the approved claim
            var claimApproval = new ClaimApproval
            {
                LecturerClaimId = id,
                ApprovedBy = User.Identity.Name,
                ApprovalStatus = "Approved",
                ApprovalDate = DateTime.Now
            };

            _context.ClaimApprovals.Add(claimApproval);
            await _context.SaveChangesAsync();

            return RedirectToAction("ClaimApproval");
        }

        // POST: Reject a claim based on the given claim ID
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var lecturerClaim = await _context.LecturerClaims.FindAsync(id);
            if (lecturerClaim == null) return NotFound();

            // Validate the claim before rejecting (optional based on requirements)
            if (!_claimApprovalValidator.Validate(lecturerClaim, out var validationErrors))
            {
                foreach (var error in validationErrors) 
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View("ClaimApproval", await _context.LecturerClaims.ToListAsync());
            }

            // Create a new ClaimApproval entry for the rejected claim
            var claimApproval = new ClaimApproval
            {
                LecturerClaimId = id,
                ApprovedBy = User.Identity.Name,
                ApprovalStatus = "Rejected",
                ApprovalDate = DateTime.Now
            };

            _context.ClaimApprovals.Add(claimApproval);
            await _context.SaveChangesAsync();

            return RedirectToAction("ClaimApproval");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}



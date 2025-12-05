using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Models;
using System.Diagnostics;

namespace ST10378422_PROG6212_POE.Controllers
{
    public class AllLecturerClaimsController : Controller
    {
        private readonly ContractClaimsContext _context;

        public AllLecturerClaimsController(ContractClaimsContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AllLecturerClaimAsync()
        {
            var Claims = await _context.LecturerClaims
            .Include(l => l.Document)
            .Include(l => l.Lecturer)
            .Where(c => _context.ClaimApprovals.Any(a => a.LecturerClaimId == c.LecturerClaimId && (a.ApprovalStatus == "Approved" || a.ApprovalStatus == "Rejected")))
            .ToListAsync();

            return View(Claims);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

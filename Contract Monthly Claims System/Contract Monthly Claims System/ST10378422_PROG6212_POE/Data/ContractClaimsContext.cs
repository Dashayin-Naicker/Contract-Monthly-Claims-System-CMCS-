using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Models;
using System.Security.Claims;

namespace ST10378422_PROG6212_POE.Data
{
    public class ContractClaimsContext : DbContext
    {
        public ContractClaimsContext()
        {
        }

        public ContractClaimsContext(DbContextOptions<ContractClaimsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ClaimApproval> ClaimApprovals { get; set; }

        public virtual DbSet<Document> Documents { get; set; }

        public virtual DbSet<Lecturer> Lecturers { get; set; }

        public virtual DbSet<LecturerClaim> LecturerClaims { get; set; }
        public virtual DbSet<Staff> Staff { get; set; }


    }
}

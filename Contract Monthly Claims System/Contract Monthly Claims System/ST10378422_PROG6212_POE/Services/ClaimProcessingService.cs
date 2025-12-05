using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Interface;
using ST10378422_PROG6212_POE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

public class ClaimProcessingService : BackgroundService
{
    // Service provider and logger are injected through constructor for dependency injection.
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ClaimProcessingService> _logger;

    // Constructor to initialize the service provider and logger.
    public ClaimProcessingService(IServiceProvider serviceProvider, ILogger<ClaimProcessingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    // This method is the main execution point for the background service.
    // It runs in a loop until the cancellation token is triggered.
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Loop until the cancellation token is triggered.
        while (!stoppingToken.IsCancellationRequested)
        {
            // Create a scope for resolving services to ensure the correct lifetime.
            using (var scope = _serviceProvider.CreateScope())
            {
                // Resolve the necessary services for context and validation.
                var context = scope.ServiceProvider.GetRequiredService<ContractClaimsContext>();
                var validator = scope.ServiceProvider.GetRequiredService<IClaimApprovalValidator>();

                // Fetch all pending claims (claims that have not been approved or rejected yet).
                // The query checks for claims where there is no associated approval status.
                var pendingClaims = await context.LecturerClaims
                    .Include(c => c.Document) // Include related document data for the claims.
                    .Include(c => c.Lecturer) // Include related lecturer data for the claims.
                    .Where(c => !context.ClaimApprovals
                        .Any(a => a.LecturerClaimId == c.LecturerClaimId &&
                                  (a.ApprovalStatus == "Approved" || a.ApprovalStatus == "Rejected"))) // Filter claims without approval status.
                    .ToListAsync();

                // Loop through each pending claim for processing.
                foreach (var claim in pendingClaims)
                {
                    // Declare a list to store validation errors (if any).
                    List<string> validationErrors;
                    // Validate the claim using the injected IClaimApprovalValidator service.
                    bool isValid = validator.Validate(claim, out validationErrors);

                    // Log the validation result or any errors that occurred during validation.
                    if (!isValid)
                    {
                        // Log the validation errors if the claim is invalid.
                        _logger.LogWarning($"Claim {claim.LecturerClaimId} failed validation with errors: {string.Join(", ", validationErrors)}");
                    }

                    // Create a new claim approval entry with the approval status determined by validation result.
                    var claimApproval = new ClaimApproval
                    {
                        LecturerClaimId = claim.LecturerClaimId,
                        ApprovedBy = "System",  // The system is marked as the approver.
                        ApprovalStatus = isValid ? "Approved" : "Rejected", // Auto-approve or reject based on validation.
                        ApprovalDate = DateTime.Now  // Set the approval date to the current time.
                    };

                    // Add the created claim approval entry to the context for persistence.
                    context.ClaimApprovals.Add(claimApproval);
                }

                // Save the changes to the database (approve/reject the claims).
                await context.SaveChangesAsync();

                // Log the number of claims processed in the current iteration.
                _logger.LogInformation($"Processed {pendingClaims.Count} claims.");
            }

            // Wait for 1 minute before processing the next batch of claims (as part of the background service loop).
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}


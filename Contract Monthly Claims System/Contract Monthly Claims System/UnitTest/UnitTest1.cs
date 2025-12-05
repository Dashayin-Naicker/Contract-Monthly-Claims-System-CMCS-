using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using ST10378422_PROG6212_POE.Models;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Controllers;
using System.Linq.Expressions;

namespace UnitTest
{
    public class UnitTest1
    {
        [Fact]
        public async Task TrackClaim_ReturnsViewWithClaims()
        {
            // Arrange: Prepare mock ClaimApproval data as IQueryable
            var mockClaimApprovals = new List<ClaimApproval>
            {
                new ClaimApproval
                {
                    LecturerClaimId = 1,
                    ApprovedBy = "Admin",
                    ApprovalStatus = "Approved",
                    ApprovalDate = System.DateTime.Now,
                    Claim = new LecturerClaim { LecturerClaimId = 1, HoursWorked = 10, TotalAmount = 100 }
                },
                new ClaimApproval
                {
                    LecturerClaimId = 2,
                    ApprovedBy = "Admin",
                    ApprovalStatus = "Pending",
                    ApprovalDate = System.DateTime.Now,
                    Claim = new LecturerClaim { LecturerClaimId = 2, HoursWorked = 5, TotalAmount = 50 }
                }
            }.AsQueryable();

            // Create a mock DbSet<ClaimApproval> and set up IQueryable behavior for async methods
            var mockSet = new Mock<DbSet<ClaimApproval>>();
            mockSet.As<IQueryable<ClaimApproval>>().Setup(m => m.Provider).Returns(mockClaimApprovals.Provider);
            mockSet.As<IQueryable<ClaimApproval>>().Setup(m => m.Expression).Returns(mockClaimApprovals.Expression);
            mockSet.As<IQueryable<ClaimApproval>>().Setup(m => m.ElementType).Returns(mockClaimApprovals.ElementType);
            mockSet.As<IQueryable<ClaimApproval>>().Setup(m => m.GetEnumerator()).Returns(mockClaimApprovals.GetEnumerator());

            // Mock the asynchronous GetAsyncEnumerator method for IAsyncEnumerable
            mockSet.As<IAsyncEnumerable<ClaimApproval>>()
                .Setup(m => m.GetAsyncEnumerator(default))
                .Returns(new TestAsyncEnumerator<ClaimApproval>(mockClaimApprovals.GetEnumerator()));

            // Set up the async query provider for handling async LINQ operations
            mockSet.As<IQueryable<ClaimApproval>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<ClaimApproval>(mockClaimApprovals.Provider));

            // Create a mock DbContext and set up the ClaimApprovals DbSet
            var mockContext = new Mock<ContractClaimsContext>();
            mockContext.Setup(c => c.ClaimApprovals).Returns(mockSet.Object);

            // Instantiate the controller with the mock context
            var controller = new TrackClaimsController(mockContext.Object);

            // Act: Invoke the TrackClaim action method asynchronously
            var result = await controller.TrackClaim();

            // Assert: Check that the action result is a ViewResult
            var viewResult = Assert.IsType<ViewResult>(result);  // Verify the result is a ViewResult

            // Assert: Ensure the model is a list of ClaimApproval
            var model = Assert.IsAssignableFrom<List<ClaimApproval>>(viewResult.Model);  // Ensure the model type is correct

            // Assert: Validate the expected number of claim approvals returned in the model
            Assert.Equal(2, model.Count);  // There should be 2 ClaimApproval objects in the list

            // Assert: Verify the approval status of the first claim is "Approved"
            Assert.Equal("Approved", model[0].ApprovalStatus);

            // Assert: Verify the approval status of the second claim is "Pending"
            Assert.Equal("Pending", model[1].ApprovalStatus);
        }
    }

    // Mock IAsyncEnumerator to simulate asynchronous enumeration over the ClaimApproval list
    public class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current => _inner.Current;  // Return the current item from the inner enumerator

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;  // Dispose of the enumerator

        // Move to the next item asynchronously
        public ValueTask<bool> MoveNextAsync() => new ValueTask<bool>(_inner.MoveNext());
    }

    // Mock IAsyncQueryProvider for handling async queries in unit tests
    public class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        public TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        // Create an IQueryable for non-generic expression (from base IQueryProvider)
        public IQueryable CreateQuery(Expression expression) => _inner.CreateQuery(expression);

        // Create an IQueryable for generic expression (TEntity)
        public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);

        // Execute the expression and return the result
        public object Execute(Expression expression) => _inner.Execute(expression);

        // Execute the expression and return a typed result
        public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);

        // Execute async query and return IAsyncEnumerable
        public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression) => new TestAsyncEnumerable<TResult>(expression);

        // Execute async query and return a Task<TResult>
        public Task<TResult> ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken) =>
            Task.FromResult(_inner.Execute<TResult>(expression));

        TResult IAsyncQueryProvider.ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();  // For compatibility with IAsyncQueryProvider
        }
    }

    // Mock async enumerable implementation for async LINQ operations in unit tests
    public class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable)
        { }

        public TestAsyncEnumerable(Expression expression) : base(expression)
        { }

        // Get an asynchronous enumerator
        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
            new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

        // Override the provider to use TestAsyncQueryProvider
        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }
}


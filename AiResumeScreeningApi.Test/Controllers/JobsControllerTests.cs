using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AiResumeScreening.Api;
using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi;
using AiResumeScreeningApi.Controllers;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Services;
using AiResumeScreeningApi.Services.Interfaces;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace AiResumeScreeningApi.Controllers.UnitTests
{
    /// <summary>
    /// Tests for JobsController.Create method.
    /// </summary>
    public partial class JobsControllerTests
    {
        private static readonly Guid FixedInternalGuid = Guid.Parse("C8383F14-EE67-4EF9-8D5B-50EA5571B619");

        /// <summary>
        /// Provides several JobCreateDto instances exercising boundary and special string cases.
        /// - Empty title (boundary)
        /// - Whitespace title (special-case)
        /// - Very long title (stress)
        /// Numeric properties use extremes to satisfy numeric edge-case guidance.
        /// </summary>
        private static IEnumerable<JobCreateDto> CreateDtoTestCases()
        {
            yield return new JobCreateDto
            {
                Title = string.Empty,
                Department = int.MinValue,
                City = 0,
                State = int.MaxValue,
                EmploymentType = 0,
                MinExperienceYrs = 0,
                MaxExperienceYrs = int.MaxValue,
                Description = string.Empty
            };

            yield return new JobCreateDto
            {
                Title = "   ",
                Department = -1,
                City = 1,
                State = 2,
                EmploymentType = 3,
                MinExperienceYrs = -5,
                MaxExperienceYrs = 5,
                Description = "Whitespace title"
            };

            yield return new JobCreateDto
            {
                Title = new string('A', 2000),
                Department = int.MaxValue,
                City = int.MinValue,
                State = int.MaxValue,
                EmploymentType = int.MaxValue,
                MinExperienceYrs = int.MinValue,
                MaxExperienceYrs = int.MaxValue,
                Description = new string('\u0001', 500) // control characters in description
            };
        }

        /// <summary>
        /// Verifies that if the service throws during CreateJobAsync, the exception is propagated by the controller.
        /// Input conditions:
        /// - Valid JobCreateDto
        /// - GetUserAsync returns a valid user
        /// - CreateJobAsync throws ArgumentException
        /// Expected result:
        /// - The controller method throws the same ArgumentException.
        /// </summary>
        #region Negative Unit test, failure path of creating a job.
        [Test]
        public void Create_ServiceThrows_ExceptionPropagated()
        {
            // Arrange
            var dto = new JobCreateDto
            {
                Title = "Valid Title",
                Department = 1,
                City = 1,
                State = 1,
                EmploymentType = 1,
                MinExperienceYrs = 0,
                MaxExperienceYrs = 1,
                Description = "Desc"
            };

            var userIdReturned = Guid.NewGuid();


            var mockService = new Mock<IJobService>(MockBehavior.Strict);
            mockService
                .Setup(s => s.GetUserAsync(FixedInternalGuid))
                .ReturnsAsync(new UsersReadDto { UserId = userIdReturned });

            mockService
                .Setup(s => s.CreateJobAsync(dto, userIdReturned))
                .ThrowsAsync(new ArgumentException("creation failed"));

            var controller = new JobsController(mockService.Object);

            // Act & Assert
            var ex = Assert.ThrowsAsync<ArgumentException>(async () => await controller.Create(dto));
            Assert.That(ex?.Message, Is.EqualTo("creation failed"));

            mockService.Verify(s => s.GetUserAsync(FixedInternalGuid), Times.Once);
            mockService.Verify(s => s.CreateJobAsync(dto, userIdReturned), Times.Once);
            mockService.VerifyNoOtherCalls();
        }
        #endregion Negative Unit test

        /// <summary>
        /// Verifies that Create returns a CreatedAtActionResult with the created JobReadDto and that route values contain the JobId.
        /// Input conditions:
        /// - Parameterized JobCreateDto values (empty/whitespace/very long titles and numeric extremes)
        /// - jobService.GetUserAsync returns a valid UsersReadDto with a user id
        /// - jobService.CreateJobAsync returns a JobReadDto with a specific JobId
        /// Expected result:
        /// - Controller returns CreatedAtActionResult containing the created JobReadDto
        /// - Route values contain an "id" entry equal to created.JobId
        /// - Underlying service methods are invoked exactly once each.
        /// </summary>
        [TestCaseSource(nameof(CreateDtoTestCases))]
        public async Task Create_ValidDto_ReturnsCreatedAtAction(JobCreateDto dto)
        {
            // Arrange
            var returnedUserId = Guid.NewGuid();
            var internalGetUserGuid = Guid.Parse("C8383F14-EE67-4EF9-8D5B-50EA5571B619");

            var createdJobId = Guid.NewGuid();
            var createdDto = new JobReadDto
            {
                JobId = createdJobId,
                Title = dto.Title,
                Description = dto.Description
            };

            var mockService = new Mock<IJobService>(MockBehavior.Strict);

            // Setup GetUserAsync to be called with the known internal guid from controller
            mockService
                .Setup(s => s.GetUserAsync(It.Is<Guid>(g => g == internalGetUserGuid)))
                .ReturnsAsync(new UsersReadDto { UserId = returnedUserId });

            // Expect CreateJobAsync to be called with the provided dto and the user id returned above
            mockService
                .Setup(s => s.CreateJobAsync(dto, returnedUserId))
                .ReturnsAsync(createdDto);

            var controller = new JobsController(mockService.Object);

            // Act
            var actionResult = await controller.Create(dto);

            // Assert
            Assert.That(actionResult, Is.Not.Null, "Expected non-null ActionResult");
            Assert.That(actionResult.Result, Is.TypeOf<CreatedAtActionResult>(), "Expected CreatedAtActionResult result");

            var createdResult = actionResult.Result as CreatedAtActionResult;
            Assert.That(createdResult?.Value, Is.SameAs(createdDto), "Expected returned value to be the same instance as createdDto");
            Assert.That(createdResult?.RouteValues, Is.Not.Null, "RouteValues should not be null");
            Assert.That(createdResult?.RouteValues.ContainsKey("id"), Is.True, "RouteValues should contain 'id' key");
            Assert.That(createdResult?.RouteValues["id"], Is.EqualTo(createdJobId), "RouteValues['id'] should equal created.JobId");
            Assert.That(createdResult?.StatusCode, Is.EqualTo(201), "CreatedAtAction should set status code 201");

            mockService.Verify(s => s.GetUserAsync(It.Is<Guid>(g => g == internalGetUserGuid)), Times.Once);
            mockService.Verify(s => s.CreateJobAsync(dto, returnedUserId), Times.Once);
            mockService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Provides several collections returned by the service to exercise:
        /// - Empty collection (boundary)
        /// - Single-item collection (simple success)
        /// - Multiple items including a null/nullable property (realistic mix)
        /// </summary>
        private static IEnumerable<object[]> GetAll_ReturnsOk_Cases()
        {
            yield return new object[] { new List<JobReadDto>() };

            yield return new object[] {
                new List<JobReadDto>
                {
                    new JobReadDto { JobId = Guid.NewGuid(), Title = "Single" }
                }
            };

            yield return new object[] {
                new List<JobReadDto>
                {
                    new JobReadDto { JobId = Guid.NewGuid(), Title = "First", City = "C1" },
                    new JobReadDto { JobId = Guid.NewGuid(), Title = null, City = "C2" }
                }
            };
        }

        /// <summary>
        /// Verifies error propagation:
        /// Input conditions:
        /// - IJobService.GetAllAsync throws InvalidOperationException.
        /// Expected result:
        /// - The controller method propagates the same InvalidOperationException.
        /// </summary>
        [Test]
        public void GetAll_ServiceThrows_ExceptionPropagated()
        {
            // Arrange
            var mockService = new Mock<IJobService>(MockBehavior.Strict);
            mockService
                .Setup(s => s.GetAllAsync())
                .ThrowsAsync(new InvalidOperationException("service failed"));

            var controller = new JobsController(mockService.Object);

            // Act & Assert
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await controller.GetAll());
            Assert.That(ex?.Message, Is.EqualTo("service failed"));

            mockService.Verify(s => s.GetAllAsync(), Times.Once);
            mockService.VerifyNoOtherCalls();
        }
    }
}
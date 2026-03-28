using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;
using TaskTracker.Core.Services;
using Xunit;

namespace TaskTracker.Tests
{
    /// <summary>
    /// Unit tests for TaskService business logic.
    ///
    /// Key testing concepts used here:
    ///
    /// ARRANGE / ACT / ASSERT (AAA pattern):
    ///   - Arrange: set up the objects and inputs
    ///   - Act:     call the method being tested
    ///   - Assert:  verify the outcome
    ///
    /// Moq: creates a fake (mock) ITaskRepository.
    ///   - The service is tested in total isolation — no database, no EF, nothing.
    ///   - We control what the mock returns, so we can test every branch of the service.
    ///   - Mock.Setup() says "when this method is called with these args, return this value."
    ///   - Mock.Verify() says "assert this method was called (or not called)."
    ///
    /// [Fact]: marks a test method in xUnit. No parameters.
    /// [Theory] + [InlineData]: runs the same test with different inputs.
    /// </summary>
    public class TaskServiceTests
    {
        // ── CreateTaskAsync tests ──────────────────────────────────────────────

        [Fact]
        public async Task CreateTask_WithValidTitle_ReturnsSuccess()
        {
            // Arrange
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Title = "Fix login bug", Priority = Priority.High };

            // Tell the mock: when CreateAsync is called with any TaskItem, return that same task.
            // It<TaskItem>.IsAny = match any argument of type TaskItem.
            mockRepo.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
                    .ReturnsAsync(task);

            var service = new TaskService(mockRepo.Object);

            // Act
            var (success, error, result) = await service.CreateTaskAsync(task);

            // Assert
            Assert.True(success);
            Assert.Null(error);
            Assert.NotNull(result);
            // Verify CreateAsync was called exactly once
            mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
        }

        [Fact]
        public async Task CreateTask_WithEmptyTitle_ReturnsFailure()
        {
            // Arrange
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Title = "   " }; // whitespace-only title
            var service = new TaskService(mockRepo.Object);

            // Act
            var (success, error, result) = await service.CreateTaskAsync(task);

            // Assert
            Assert.False(success);
            Assert.NotNull(error);          // should have an error message
            Assert.Null(result);            // no task should be returned
            // Verify the repo was NEVER called — business rule rejected it before hitting the DB
            mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateTask_WithNullOrEmptyTitle_ReturnsFailure(string? title)
        {
            // Theory lets us test the same rule with multiple inputs.
            // This catches null, empty string, and whitespace all at once.
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Title = title! };
            var service = new TaskService(mockRepo.Object);

            var (success, _, _) = await service.CreateTaskAsync(task);

            Assert.False(success);
            mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        [Fact]
        public async Task CreateTask_WithTitleOver200Chars_ReturnsFailure()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Title = new string('x', 201) };
            var service = new TaskService(mockRepo.Object);

            var (success, error, _) = await service.CreateTaskAsync(task);

            Assert.False(success);
            Assert.Contains("200", error); // error message mentions the limit
            mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        [Fact]
        public async Task CreateTask_SetsCreatedAtToUtcNow()
        {
            // Verify the service sets CreatedAt server-side (client can't fake it)
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Title = "Test task" };
            mockRepo.Setup(r => r.CreateAsync(It.IsAny<TaskItem>())).ReturnsAsync(task);
            var service = new TaskService(mockRepo.Object);
            var before = DateTime.UtcNow;

            await service.CreateTaskAsync(task);

            Assert.True(task.CreatedAt >= before);
            Assert.True(task.CreatedAt <= DateTime.UtcNow);
        }

        // ── UpdateTaskAsync tests ──────────────────────────────────────────────

        [Fact]
        public async Task UpdateTask_WhenTaskDoesNotExist_ReturnsFailure()
        {
            var mockRepo = new Mock<ITaskRepository>();
            // Mock: task 99 does not exist
            mockRepo.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);
            var task = new TaskItem { Id = 99, Title = "Ghost task" };
            var service = new TaskService(mockRepo.Object);

            var (success, error, _) = await service.UpdateTaskAsync(task);

            Assert.False(success);
            Assert.Contains("not found", error, StringComparison.OrdinalIgnoreCase);
            mockRepo.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTask_WithValidData_SetsUpdatedAt()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var task = new TaskItem { Id = 1, Title = "Valid task" };
            mockRepo.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync(task);
            var service = new TaskService(mockRepo.Object);
            var before = DateTime.UtcNow;

            await service.UpdateTaskAsync(task);

            Assert.NotNull(task.UpdatedAt);
            Assert.True(task.UpdatedAt >= before);
        }

        // ── DeleteTaskAsync tests ──────────────────────────────────────────────

        [Fact]
        public async Task DeleteTask_WhenTaskDoesNotExist_ReturnsFailure()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.ExistsAsync(42)).ReturnsAsync(false);
            var service = new TaskService(mockRepo.Object);

            var (success, error) = await service.DeleteTaskAsync(42);

            Assert.False(success);
            Assert.NotNull(error);
            mockRepo.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteTask_WhenTaskExists_CallsDeleteAndReturnsSuccess()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.ExistsAsync(5)).ReturnsAsync(true);
            mockRepo.Setup(r => r.DeleteAsync(5)).Returns(Task.CompletedTask);
            var service = new TaskService(mockRepo.Object);

            var (success, error) = await service.DeleteTaskAsync(5);

            Assert.True(success);
            Assert.Null(error);
            mockRepo.Verify(r => r.DeleteAsync(5), Times.Once);
        }

        // ── TaskItem model tests ───────────────────────────────────────────────

        [Fact]
        public void TaskItem_TotalBudget_SumsAllBudgetEntries()
        {
            // These tests have no async and no mock — they test pure C# model logic.
            var task = new TaskItem
            {
                Title = "Test",
                BudgetEntries = new List<BudgetEntry>
                {
                    new BudgetEntry { Amount = 100m, Description = "Labor",    Category = BudgetCategory.Labor },
                    new BudgetEntry { Amount = 50.50m, Description = "Tools",  Category = BudgetCategory.Materials },
                    new BudgetEntry { Amount = 25m, Description = "License",   Category = BudgetCategory.Software }
                }
            };

            Assert.Equal(175.50m, task.TotalBudget);
        }

        [Fact]
        public void TaskItem_TotalBudget_WithNoBudgetEntries_ReturnsZero()
        {
            var task = new TaskItem { Title = "Empty task" };
            Assert.Equal(0m, task.TotalBudget);
        }
    }
}

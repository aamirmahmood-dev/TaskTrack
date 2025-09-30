using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Enums;
using TaskTrack.Models;
using TaskTrack.Queries;
using Xunit;

namespace TaskTrackUnitTest.Queries
{
    public class GetWorkerTaskByIdTests : IDisposable
    {
        private readonly TaskTrackDbContext _context;
        private readonly GetWorkerTaskById _query;

        public GetWorkerTaskByIdTests()
        {
            var options = new DbContextOptionsBuilder<TaskTrackDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TaskTrackDbContext(options);
            _query = new GetWorkerTaskById(_context);
        }

        [Fact]
        public async Task GetWorkerTaskByIdAsync_ExistingId_ReturnsWorkerTask()
        {
            // Arrange
            var workerTask = new WorkerTask
            {
                Id = 1,
                Title = "Test Task",
                Description = "Test Description",
                Status = WorkerTaskStatus.Pending,
                DueDate = DateTime.Now.AddDays(7)
            };

            _context.WorkerTasks.Add(workerTask);
            await _context.SaveChangesAsync();

            // Act
            var result = await _query.GetWorkerTaskByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Task", result.Title);
            Assert.Equal("Test Description", result.Description);
            Assert.Equal(WorkerTaskStatus.Pending, result.Status);
        }

        [Fact]
        public async Task GetWorkerTaskByIdAsync_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _query.GetWorkerTaskByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetWorkerTaskByIdAsync_ZeroId_ReturnsNull()
        {
            // Act
            var result = await _query.GetWorkerTaskByIdAsync(0);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetWorkerTaskByIdAsync_NegativeId_ReturnsNull()
        {
            // Act
            var result = await _query.GetWorkerTaskByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
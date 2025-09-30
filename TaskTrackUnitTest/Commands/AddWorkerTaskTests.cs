using Microsoft.EntityFrameworkCore;
using TaskTrack.Commands;
using TaskTrack.DbContext;
using TaskTrack.Enums;
using TaskTrack.Models;
using Xunit;

namespace TaskTrackUnitTest.Commands
{
    public class AddWorkerTaskTests : IDisposable
    {
        private readonly TaskTrackDbContext _context;
        private readonly AddWorkerTask _addWorkerTask;

        public AddWorkerTaskTests()
        {
            var options = new DbContextOptionsBuilder<TaskTrackDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TaskTrackDbContext(options);
            _addWorkerTask = new AddWorkerTask(_context);
        }

        [Fact]
        public async Task AddWorkerTaskAsync_ShouldThrowError_WhenTaskISNull()
        {
            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() => _addWorkerTask.AddWorkerTaskAsync(null));
        }

        [Fact]
        public async Task AddWorkerTaskAsync_ShouldAddTaskToDatabase_AndReturnTask()
        {
            // Arrange
            var workerTask = new WorkerTask
            {
                Title = "Test Task",
                Description = "Test Description",
                Status = WorkerTaskStatus.Pending,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act
            var result = await _addWorkerTask.AddWorkerTaskAsync(workerTask);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(workerTask.Title, result.Title);
            Assert.Equal(workerTask.Description, result.Description);
            Assert.Equal(workerTask.Status, result.Status);
            Assert.Equal(workerTask.DueDate, result.DueDate);

            var taskInDb = await _context.WorkerTasks.FirstOrDefaultAsync(t => t.Title == "Test Task");
            Assert.NotNull(taskInDb);
            Assert.Equal(workerTask.Title, taskInDb.Title);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
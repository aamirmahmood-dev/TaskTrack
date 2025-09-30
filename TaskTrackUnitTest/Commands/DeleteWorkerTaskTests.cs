using Microsoft.EntityFrameworkCore;
using TaskTrack.Commands;
using TaskTrack.DbContext;
using TaskTrack.Enums;
using TaskTrack.Models;
using Xunit;

namespace TaskTrackUnitTest.Commands
{
    public class DeleteWorkerTaskTests
    {
        private TaskTrackDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<TaskTrackDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new TaskTrackDbContext(options);
        }

        [Fact]
        public async Task DeleteWorkerTaskAsync_ExistingTask_ReturnsTrue()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var deleteWorkerTask = new DeleteWorkerTask(context);

            var workerTask = new WorkerTask
            {
                Id = 1,
                Title = "Test Task",
                Description = "Test Description",
                Status = WorkerTaskStatus.Pending,
                DueDate = DateTime.Now.AddDays(1)
            };

            context.WorkerTasks.Add(workerTask);
            await context.SaveChangesAsync();

            // Act
            var result = await deleteWorkerTask.DeleteWorkerTaskAsync(1);

            // Assert
            Assert.True(result);
            var deletedTask = await context.WorkerTasks.FindAsync(1);
            Assert.Null(deletedTask);
        }

        [Fact]
        public async Task DeleteWorkerTaskAsync_NonExistingTask_ReturnsFalse()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var deleteWorkerTask = new DeleteWorkerTask(context);

            // Act
            var result = await deleteWorkerTask.DeleteWorkerTaskAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteWorkerTaskAsync_EmptyDatabase_ReturnsFalse()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var deleteWorkerTask = new DeleteWorkerTask(context);

            // Act
            var result = await deleteWorkerTask.DeleteWorkerTaskAsync(1);

            // Assert
            Assert.False(result);
        }
    }
}
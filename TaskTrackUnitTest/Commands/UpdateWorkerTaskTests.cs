using Microsoft.EntityFrameworkCore;
using TaskTrack.Commands;
using TaskTrack.DbContext;
using TaskTrack.Enums;
using TaskTrack.Models;
using Xunit;

namespace TaskTrackUnitTest.Commands
{
    public class UpdateWorkerTaskTests
    {
        private TaskTrackDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<TaskTrackDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new TaskTrackDbContext(options);
        }

        [Fact]
        public async Task UpdateWorkerTaskAsync_ValidTask_ReturnsTrue()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var updateWorkerTask = new UpdateWorkerTask(context);

            var workerTask = new WorkerTask
            {
                Id = 1,
                Title = "Original Title",
                Description = "Original Description",
                Status = WorkerTaskStatus.Pending,
                DueDate = DateTime.Now.AddDays(7)
            };

            context.WorkerTasks.Add(workerTask);
            await context.SaveChangesAsync();

            // Modify the task
            workerTask.Title = "Updated Title";
            workerTask.Status = WorkerTaskStatus.InProgress;

            // Act
            var result = await updateWorkerTask.UpdateWorkerTaskAsync(workerTask, 1);

            // Assert
            Assert.True(result);
            var updatedTask = await context.WorkerTasks.FindAsync(1);
            Assert.Equal("Updated Title", updatedTask.Title);
            Assert.Equal(WorkerTaskStatus.InProgress, updatedTask.Status);
        }

        [Fact]
        public async Task UpdateWorkerTaskAsync_NonExistentTask_ReturnsFalse()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var updateWorkerTask = new UpdateWorkerTask(context);

            var workerTask = new WorkerTask
            {
                Id = 999,
                Title = "Non-existent Task",
                Description = "This task doesn't exist",
                Status = WorkerTaskStatus.Pending,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act
            var result = await updateWorkerTask.UpdateWorkerTaskAsync(workerTask, 999);

            // Assert
            Assert.False(result);
        }
    }
}
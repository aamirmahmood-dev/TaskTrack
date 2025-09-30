using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Enums;
using TaskTrack.Models;
using TaskTrack.Queries;
using Xunit;

namespace TaskTrackUnitTest.Queries
{
    public class GetWorkerTaskListTests : IDisposable
    {
        private readonly TaskTrackDbContext _context;
        private readonly GetWorkerTaskList _query;

        public GetWorkerTaskListTests()
        {
            var options = new DbContextOptionsBuilder<TaskTrackDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TaskTrackDbContext(options);
            _query = new GetWorkerTaskList(_context);
        }

        [Fact]
        public async Task GetWorkerTaskListAsync_ReturnsEmptyList_WhenNoTasksExist()
        {
            // Act
            var result = await _query.GetWorkerTaskListAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetWorkerTaskListAsync_ReturnsAllTasks_WhenTasksExist()
        {
            // Arrange
            var tasks = new List<WorkerTask>
            {
                new WorkerTask
                {
                    Id = 1,
                    Title = "Task 1",
                    Description = "Description 1",
                    Status = WorkerTaskStatus.Pending,
                    DueDate = DateTime.Now.AddDays(1)
                },
                new WorkerTask
                {
                    Id = 2,
                    Title = "Task 2",
                    Description = "Description 2",
                    Status = WorkerTaskStatus.InProgress,
                    DueDate = DateTime.Now.AddDays(2)
                },
                new WorkerTask
                {
                    Id = 3,
                    Title = "Task 3",
                    Description = null,
                    Status = WorkerTaskStatus.Completed,
                    DueDate = DateTime.Now.AddDays(3)
                }
            };

            _context.WorkerTasks.AddRange(tasks);
            await _context.SaveChangesAsync();

            // Act
            var result = await _query.GetWorkerTaskListAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());

            var resultList = result.ToList();
            Assert.Contains(resultList, t => t.Title == "Task 1" && t.Status == WorkerTaskStatus.Pending);
            Assert.Contains(resultList, t => t.Title == "Task 2" && t.Status == WorkerTaskStatus.InProgress);
            Assert.Contains(resultList, t => t.Title == "Task 3" && t.Status == WorkerTaskStatus.Completed);
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
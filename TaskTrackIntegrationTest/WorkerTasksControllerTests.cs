using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using System.Net;
using System.Text.Json;
using TaskTrack.Enums;
using TaskTrack.Interfaces;
using TaskTrack.Models;
using Xunit;

namespace TaskTrackIntegrationTest
{
    public class WorkerTasksControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public WorkerTasksControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove existing IWorkerTaskGateway registration
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IWorkerTaskGateway));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add mock IWorkerTaskGateway
                    var mockGateway = new Mock<IWorkerTaskGateway>();
                    mockGateway.Setup(g => g.GetWorkerTaskList())
                        .ReturnsAsync(GetTestWorkerTasks());

                    services.AddSingleton(mockGateway.Object);
                });
            }).CreateClient();
        }

        [Fact]
        public async Task GetWorkerTasks_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/WorkerTasks");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        }

        [Fact]
        public async Task GetWorkerTasks_ReturnsExpectedWorkerTasks()
        {
            // Act
            var response = await _client.GetAsync("/api/WorkerTasks");
            var content = await response.Content.ReadAsStringAsync();
            var tasks = JsonSerializer.Deserialize<List<WorkerTask>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(tasks);
            Assert.Equal(2, tasks.Count);
            Assert.Contains(tasks, t => t.Title == "Test Task 1");
            Assert.Contains(tasks, t => t.Title == "Test Task 2");
        }

        [Fact]
        public async Task GetWorkerTasks_ReturnsEmptyListWhenNoTasks()
        {
            // Arrange
            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IWorkerTaskGateway));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    var mockGateway = new Mock<IWorkerTaskGateway>();
                    mockGateway.Setup(g => g.GetWorkerTaskList())
                        .ReturnsAsync(new List<WorkerTask>());

                    services.AddSingleton(mockGateway.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/api/WorkerTasks");
            var content = await response.Content.ReadAsStringAsync();
            var tasks = JsonSerializer.Deserialize<List<WorkerTask>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(tasks);
            Assert.Empty(tasks);
        }

        private static IEnumerable<WorkerTask> GetTestWorkerTasks()
        {
            return new List<WorkerTask>
            {
                new WorkerTask
                {
                    Id = 1,
                    Title = "Test Task 1",
                    Description = "Test Description 1",
                    Status = WorkerTaskStatus.Pending,
                    DueDate = DateTime.Now.AddDays(7)
                },
                new WorkerTask
                {
                    Id = 2,
                    Title = "Test Task 2",
                    Description = "Test Description 2",
                    Status = WorkerTaskStatus.InProgress,
                    DueDate = DateTime.Now.AddDays(14)
                }
            };
        }
    }
}
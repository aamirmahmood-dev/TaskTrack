namespace TaskTrack.DbContext
{
    public class TaskTrackDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public TaskTrackDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<TaskTrackDbContext> options) : base(options)
        {
        }
        public Microsoft.EntityFrameworkCore.DbSet<Models.WorkerTask> WorkerTasks { get; set; } = null!;
    }
}

using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Commands
{
    public class AddWorkerTask : IAddWorkerTask
    {
        private readonly TaskTrackDbContext _dbContext;
        public AddWorkerTask(TaskTrackDbContext context)
        {
            _dbContext = context;
        }
        public async Task<WorkerTask> AddWorkerTaskAsync(WorkerTask workerTask)
        {
            _dbContext.WorkerTasks.Add(workerTask);
            await _dbContext.SaveChangesAsync();
            return workerTask;
        }
    }
}

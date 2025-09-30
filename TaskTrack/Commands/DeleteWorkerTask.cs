using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Commands
{
    public class DeleteWorkerTask : IDeleteWorkerTask
    {
        private readonly TaskTrackDbContext _dbContext;
        public DeleteWorkerTask(TaskTrackDbContext context)
        {
            _dbContext = context;
        }
        public async Task<bool> DeleteWorkerTaskAsync(int id)
        {
            var workerTask = await _dbContext.WorkerTasks.FindAsync(id);
            if (workerTask == null)
            {
                return false;
            }

            _dbContext.WorkerTasks.Remove(workerTask);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}

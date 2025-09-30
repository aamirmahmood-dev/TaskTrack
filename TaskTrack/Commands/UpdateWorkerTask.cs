using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Commands
{
    public class UpdateWorkerTask : IUpdateWorkerTask
    {
        private readonly TaskTrackDbContext _dbContext;
        public UpdateWorkerTask(TaskTrackDbContext context)
        {
            _dbContext = context;
        }
        public async Task<bool> UpdateWorkerTaskAsync(WorkerTask workerTask, int id)
        {
            _dbContext.Entry(workerTask).State = EntityState.Modified;

            try
            {
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkerTaskExists(id))
                {
                    return false;
                }
                else
                {
                    throw;
                }
            }
        }

        private bool WorkerTaskExists(int id)
        {
            return _dbContext.WorkerTasks.Any(e => e.Id == id);
        }
    }
}

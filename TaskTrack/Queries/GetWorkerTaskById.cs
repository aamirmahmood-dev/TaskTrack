using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Queries
{
    public class GetWorkerTaskById : IGetWorkerTaskById
    {
        private readonly TaskTrackDbContext _dbContext;
        public GetWorkerTaskById(TaskTrackDbContext context)
        {
            _dbContext = context;
        }
        public async Task<WorkerTask?> GetWorkerTaskByIdAsync(int id)
        {
            return await _dbContext.WorkerTasks.FindAsync(id);
        }
    }
}

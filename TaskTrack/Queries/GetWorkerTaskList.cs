using Microsoft.EntityFrameworkCore;
using TaskTrack.DbContext;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Queries
{
    public class GetWorkerTaskList : IGetWorkerTaskList
    {
        private readonly TaskTrackDbContext _dbContext;
        public GetWorkerTaskList(TaskTrackDbContext context)
        {
            _dbContext = context;
        }
        public async Task<IEnumerable<WorkerTask>> GetWorkerTaskListAsync()
        {
            return await _dbContext.WorkerTasks.ToListAsync();
        }
    }
}

using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IUpdateWorkerTask
    {
        Task<bool> UpdateWorkerTaskAsync(WorkerTask workerTask, int id);
    }
}

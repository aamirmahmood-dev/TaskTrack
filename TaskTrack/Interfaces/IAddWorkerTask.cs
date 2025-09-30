using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IAddWorkerTask
    {
        Task<WorkerTask> AddWorkerTaskAsync(WorkerTask workerTask);
    }
}

using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IGetWorkerTaskById
    {
        Task<WorkerTask?> GetWorkerTaskByIdAsync(int id);
    }
}

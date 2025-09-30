using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IWorkerTaskGateway
    {
        Task<IEnumerable<WorkerTask>> GetWorkerTaskList();
        Task<WorkerTask?> GetWorkerTaskById(int id);
        Task<WorkerTask> AddWorkerTask(WorkerTask workerTask);
        Task<bool> UpdateWorkerTask(WorkerTask workerTask, int id);
        Task<bool> DeleteWorkerTask(int id);
    }
}

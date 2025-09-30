using TaskTrack.Models;

namespace TaskTrack.Interfaces
{
    public interface IGetWorkerTaskList
    {
        Task<IEnumerable<WorkerTask>> GetWorkerTaskListAsync();
    }
}

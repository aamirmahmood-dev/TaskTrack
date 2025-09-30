using TaskTrack.Enums;
using TaskTrack.Interfaces;
using TaskTrack.Models;

namespace TaskTrack.Gateways
{
    public class WorkerTaskGateway : IWorkerTaskGateway
    {
        private readonly IGetWorkerTaskList _getWorkerTaskList;
        private readonly IGetWorkerTaskById _getWorkerTaskById;
        private readonly IAddWorkerTask _addWorkerTask;
        private readonly IUpdateWorkerTask _updateWorkerTask;
        private readonly IDeleteWorkerTask _deleteWorkerTask;
        public WorkerTaskGateway(IGetWorkerTaskList getWorkerTaskList, IGetWorkerTaskById getWorkerTaskById, IAddWorkerTask addWorkerTask, IUpdateWorkerTask updateWorkerTask, IDeleteWorkerTask deleteWorkerTask)
        {
            _getWorkerTaskList = getWorkerTaskList;
            _getWorkerTaskById = getWorkerTaskById;
            _addWorkerTask = addWorkerTask;
            _updateWorkerTask = updateWorkerTask;
            _deleteWorkerTask = deleteWorkerTask;
        }
        public async Task<IEnumerable<WorkerTask>> GetWorkerTaskList()
        {
            return await _getWorkerTaskList.GetWorkerTaskListAsync();
        }
        public async Task<WorkerTask?> GetWorkerTaskById(int id)
        {
            if(id <= 0) throw new ArgumentOutOfRangeException("Id should be greater than 0");
            return await _getWorkerTaskById.GetWorkerTaskByIdAsync(id);
        }
        public async Task<WorkerTask> AddWorkerTask(WorkerTask workerTask)
        {
            await ValidateWorkerTask(workerTask);
            return await _addWorkerTask.AddWorkerTaskAsync(workerTask);
        }
        public async Task<bool> UpdateWorkerTask(WorkerTask workerTask, int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException("Id should be greater than 0");
            await ValidateWorkerTask(workerTask);
            return await _updateWorkerTask.UpdateWorkerTaskAsync(workerTask, id);
        }
        public async Task<bool> DeleteWorkerTask(int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException("Id should be greater than 0");
            return await _deleteWorkerTask.DeleteWorkerTaskAsync(id);
        }
        private static Task ValidateWorkerTask(WorkerTask workerTask)
        {
            if (workerTask == null)
                throw new ArgumentNullException(nameof(workerTask));

            if (string.IsNullOrWhiteSpace(workerTask.Title))
                throw new ArgumentException("Title cannot be empty", nameof(workerTask));

            if (!Enum.IsDefined(typeof(WorkerTaskStatus), workerTask.Status))
                throw new ArgumentException("Invalid task status", nameof(workerTask));

            if (workerTask.DueDate == default)
                throw new ArgumentException("Due date must be provided", nameof(workerTask));
            return Task.CompletedTask;
        }
    }
}

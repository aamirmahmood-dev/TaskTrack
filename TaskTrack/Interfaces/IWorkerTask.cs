using TaskTrack.Enums;

namespace TaskTrack.Interfaces
{
    public interface IWorkerTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public WorkerTaskStatus Status { get; set; }
        public DateTime DueDate { get; set; }
    }
}

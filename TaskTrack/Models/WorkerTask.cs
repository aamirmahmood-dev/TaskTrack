using TaskTrack.Enums;
using TaskTrack.Interfaces;

namespace TaskTrack.Models
{
    public class WorkerTask : IWorkerTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public WorkerTaskStatus Status { get; set; }
        public DateTime DueDate { get; set; }
    }
}

namespace TaskTrack.Interfaces
{
    public interface IDeleteWorkerTask
    {
        Task<bool> DeleteWorkerTaskAsync(int id);
    }
}

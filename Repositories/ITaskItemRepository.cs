using Course_Management_System.Models;

namespace Course_Management_System.Repositories
{
    // Interface for TaskItem Repository
    public interface ITaskItemRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem? GetById(int id);
        void Add(TaskItem taskItem);
        void Update(TaskItem taskItem);
        void Delete(TaskItem taskItem);
    }
}

using Course_Management_System.Data;
using Course_Management_System.Models;

namespace Course_Management_System.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly AppDbContext _context;

        public TaskItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TaskItem> GetAll()
        {
            return _context.TaskItems
                .OrderBy(task => task.DueDateUtc)
                .ToList();
        }

        public TaskItem? GetById(int id)
        {
            return _context.TaskItems.Find(id);
        }

        public void Add(TaskItem taskItem)
        {
            _context.TaskItems.Add(taskItem);
        }

        public void Update(TaskItem taskItem)
        {
            var existingTask = _context.TaskItems.Find(taskItem.Id);

            if (existingTask != null)
            {
                _context.Entry(existingTask).CurrentValues.SetValues(taskItem);
            }
        }

        public void Delete(TaskItem taskItem)
        {
            _context.TaskItems.Remove(taskItem);
        }
    }
}

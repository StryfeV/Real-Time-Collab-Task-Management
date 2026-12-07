using Course_Management_System.Data;
using Course_Management_System.Models;

// TaskItem Repository Implementation
namespace Course_Management_System.Repositories
{
    // Implementation of ITaskItemRepository
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly AppDbContext _context;

        public TaskItemRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all TaskItems ordered by DueDateUtc
        public IEnumerable<TaskItem> GetAll()
        {
            return _context.TaskItems
                .OrderBy(task => task.DueDateUtc)
                .ToList();
        }

        // Get a TaskItem by its ID
        public TaskItem? GetById(int id)
        {
            return _context.TaskItems.Find(id);
        }

        // Add a new TaskItem to the database
        public void Add(TaskItem taskItem)
        {
            _context.TaskItems.Add(taskItem);
        }

        // Update an existing TaskItem in the database
        public void Update(TaskItem taskItem)
        {
            var existingTask = _context.TaskItems.Find(taskItem.Id);

            if (existingTask != null)
            {
                _context.Entry(existingTask).CurrentValues.SetValues(taskItem);
            }
        }

        // Delete a TaskItem from the database
        public void Delete(TaskItem taskItem)
        {
            _context.TaskItems.Remove(taskItem);
        }
    }
}

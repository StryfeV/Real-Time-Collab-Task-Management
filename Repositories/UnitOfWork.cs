using Course_Management_System.Data;

// Coordinates the task item repository and the database context.
namespace Course_Management_System.Repositories
{
    // UnitOfWork class to manage repositories and database context
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ITaskItemRepository TaskItems { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            TaskItems = new TaskItemRepository(context);
        }

        // Save changes to the database asynchronously
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
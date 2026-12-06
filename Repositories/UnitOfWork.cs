using Course_Management_System.Data;

// Coordinates the task item repository and the database context.
namespace Course_Management_System.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ITaskItemRepository TaskItems { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            TaskItems = new TaskItemRepository(context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}